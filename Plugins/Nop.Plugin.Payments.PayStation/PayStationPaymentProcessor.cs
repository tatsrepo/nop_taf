using Nop.Core;
using Nop.Core.Domain.Orders;
using Nop.Core.Domain.Payments;
using Nop.Core.Plugins;
using Nop.Plugin.Payments.PayStation.Controllers;
using Nop.Services.Configuration;
using Nop.Services.Localization;
using Nop.Services.Logging;
using Nop.Services.Orders;
using Nop.Services.Payments;
using Nop.Services.Tasks;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Web;
using System.Web.Routing;
using System.Xml.Linq;

namespace Nop.Plugin.Payments.PayStation
{
	public class PayStationPaymentProcessor : BasePlugin, IPaymentMethod
	{
		PayStationPaymentSettings settings;
		ISettingService settingService;
		IOrderService orderService;
		IOrderProcessingService orderProcessingService;
		IScheduleTaskService scheduleTaskService;

		HttpContextBase httpContext;

		ILogger logger;

		public PayStationPaymentProcessor(
			PayStationPaymentSettings settings,
			ISettingService settingService,
			IOrderService orderService,
			IOrderProcessingService orderProcessingService,
			IScheduleTaskService scheduleTaskService,
			ILogger logger,
			HttpContextBase httpContext)
		{
			this.settings = settings;
			this.settingService = settingService;
			this.orderService = orderService;
			this.orderProcessingService = orderProcessingService;
			this.scheduleTaskService = scheduleTaskService;
			this.logger = logger;
			this.httpContext = httpContext;

			//put this here to disable server certificate validation
			ServicePointManager.ServerCertificateValidationCallback +=
				delegate (object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
				{
					return true; // **** Always accept
				};
		}

		public ProcessPaymentResult ProcessPayment(ProcessPaymentRequest processPaymentRequest)
		{
			var result = new ProcessPaymentResult();
			result.NewPaymentStatus = PaymentStatus.Pending;
			return result;
		}

		public void PostProcessPayment(PostProcessPaymentRequest postProcessPaymentRequest)
		{
			string postArea = "PostProcessPaymentRequest"; //WDV044
			try
			{
				ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

				postProcessPaymentRequest.Order.AuthorizationTransactionId = string.Format("T{0}I{1}M", postProcessPaymentRequest.Order.Id.ToString(), DateTime.UtcNow.ToString("yyMMddHHmm"));
				orderService.UpdateOrder(postProcessPaymentRequest.Order);

				StringBuilder sb = new StringBuilder();
				sb.Append("?paystation=_empty");															//required (yes, even though it's empty)
				sb.AppendFormat("&pstn_pi={0}", settings.PayStationId);										//Paystation Id
				sb.AppendFormat("&pstn_gi={0}", settings.GatewayId);										//Gateway Id
				sb.AppendFormat("&pstn_ms={0}", postProcessPaymentRequest.Order.AuthorizationTransactionId);//Merchant Session Id
				sb.AppendFormat("&pstn_am={0}", (int)(postProcessPaymentRequest.Order.OrderTotal * 100));   //Transaction Amount
				sb.Append("&pstn_nr=t");																	//No Redirect Flag - Required
				sb.Append("&pstn_cu=NZD");																	//Currency
				sb.AppendFormat("&pstn_tm={0}", settings.TestMode ? "t" : string.Empty);					//Test Mode

				sb.AppendFormat("&pstn_mr={0}", "Online purchase");											//merchant reference - Optional
				sb.AppendFormat("&pstn_mc={0}", postProcessPaymentRequest.Order.Customer.Email);			//customer reference - Optional
				sb.AppendFormat("&pstn_mo={0}", postProcessPaymentRequest.Order.OrderGuid.ToString("N"));	//order reference - Optional

				postProcessPaymentRequest.Order.OrderNotes.Add(new OrderNote
				{
					DisplayToCustomer = false,
					CreatedOnUtc = DateTime.UtcNow,
					Note = "Requesting url from PayStation\r\n" + sb.ToString(),
				});

				//WDV038 - Force TLSv1.2
				postArea = "PostProcessPaymentRequest-Create Request Stream"; //WDV044
				HttpWebRequest request = WebRequest.Create(settings.Url) as HttpWebRequest;
				request.Method = "POST";
				request.ContentLength = Encoding.UTF8.GetByteCount(sb.ToString());

				postArea = "PostProcessPaymentRequest-Write Request Stream"; //WDV044
				var requestStream = request.GetRequestStream();
				StreamWriter streamWriter = new StreamWriter(requestStream);
				using (streamWriter)
				{
					streamWriter.Write(sb.ToString());
				}

				//WDV038 - Force TLSv1.2
				postArea = "PostProcessPaymentRequest-Get Response Stream"; //WDV044
				HttpWebResponse webResponse = request.GetResponse() as HttpWebResponse;
				var responseStream = webResponse.GetResponseStream();

				XDocument document = XDocument.Load(responseStream);

				string respMsg = "Received url response from PayStation\r\n" + document.ToString();
				//WDV044
				postProcessPaymentRequest.Order.OrderNotes.Add(new OrderNote
				{
					DisplayToCustomer = false,
					CreatedOnUtc = DateTime.UtcNow,
					Note = respMsg,
				});
				logger.Information(respMsg);

				postArea = "PostProcessPaymentRequest-Check Url";
				XElement url = document.Root.Element("DigitalOrder");

				if (url == null)
					throw new NopException("Received an invalid response from PayStation");

				logger.Information("Redirecting to:"+ url);

				httpContext.Response.Redirect((string)url);
			}
			catch (Exception ex)
			{
				logger.Error("PayStation: Error in PostProcessPayment - " + postArea, ex);
				//WDV044
				postProcessPaymentRequest.Order.OrderNotes.Add(new OrderNote
				{
					DisplayToCustomer = false,
					CreatedOnUtc = DateTime.UtcNow,
					Note = ex.Message,
				});
				throw;
			}
		}

		public void QuickLookup(Order order)
		{
			try
			{
				if (!orderProcessingService.CanMarkOrderAsPaid(order))
					return;

				string quickLookupUrl = string.Format("https://payments.paystation.co.nz/lookup/?pi={0}&ms={1}", settings.PayStationId, order.AuthorizationTransactionId);

				order.OrderNotes.Add(new OrderNote()
				{
					DisplayToCustomer = false,
					CreatedOnUtc = DateTime.UtcNow,
					Note = "Executing QuickLookup for PayStation\r\n" + quickLookupUrl,
				});
				orderService.UpdateOrder(order);

				//WDV038 - Force TLSv1.2
				ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
				HttpWebRequest request = WebRequest.Create(quickLookupUrl) as HttpWebRequest;
				request.Method = "GET";

				HttpWebResponse webResponse = request.GetResponse() as HttpWebResponse;
				var responseStream = webResponse.GetResponseStream();

				XDocument document = XDocument.Load(responseStream);

				order.OrderNotes.Add(new OrderNote()
				{
					DisplayToCustomer = false,
					CreatedOnUtc = DateTime.UtcNow,
					Note = "QuickLookup response from PayStation\r\n" + document.ToString()
				});
				orderService.UpdateOrder(order);

				XElement lookupStatus = document.Root.Element("LookupStatus");

				if ((string)lookupStatus.Element("LookupCode") != "00")
				{
					string msg = (string)lookupStatus.Element("LookupMessage"); //WDV040
					logger.Error(string.Format("PayStation: QuickLookup failed for order {0}. Message:  {1}", order.Id, msg)); //WDV040
					orderProcessingService.CancelOrder(order, false);
					return;
				}

				XElement lookupResponse = document.Root.Element("LookupResponse");
				var paystationErrorCode = (string)lookupResponse.Element("PaystationErrorCode");
				var paystationErrorMessage = (string)lookupResponse.Element("PaystationErrorMessage");

				//the error code will be empty/null and the error message will be "Incomplete" if the user is yet
				//to enter any details
				//we'll just leave the order if that is the case
				//website operator will have to cancel this order manually
				if (string.IsNullOrEmpty(paystationErrorCode) && paystationErrorMessage == "Incomplete")
				{
					orderProcessingService.CancelOrder(order, false);   //WDV040
					return;
				}

				if (paystationErrorCode == "0")
				{
					//the error code will be "0" if the transaction is complete with no errors and we can mark it as paid
					orderProcessingService.MarkOrderAsPaid(order);
				}
				else
				{
					//if the error code is set to something else that means the transaction failed so we'll cancel it
					orderProcessingService.CancelOrder(order, false);
				}
			}
			catch (Exception ex)
			{
				logger.Error("PayStation: Error in QuickLookup", ex);
				throw;
			}
		}

		public decimal GetAdditionalHandlingFee() => 0;

		public CapturePaymentResult Capture(CapturePaymentRequest capturePaymentRequest)
		{
			var result = new CapturePaymentResult();
			result.AddError("Capture method not supported");
			return result;
		}

		public RefundPaymentResult Refund(RefundPaymentRequest refundPaymentRequest)
		{
			var result = new RefundPaymentResult();
			result.AddError("Refund method not supported");
			return result;
		}

		public VoidPaymentResult Void(VoidPaymentRequest voidPaymentRequest)
		{
			var result = new VoidPaymentResult();
			result.AddError("Void method not supported");
			return result;
		}

		public ProcessPaymentResult ProcessRecurringPayment(ProcessPaymentRequest processPaymentRequest)
		{
			var result = new ProcessPaymentResult();
			result.AddError("Recurring payment not supported");
			return result;
		}

		public CancelRecurringPaymentResult CancelRecurringPayment(CancelRecurringPaymentRequest cancelPaymentRequest)
		{
			var result = new CancelRecurringPaymentResult();
			result.AddError("Recurring payment not supported");
			return result;
		}

		public bool CanRePostProcessPayment(Order order)
		{
			if (order == null)
				throw new ArgumentNullException("order");

			if (order.OrderStatus != OrderStatus.Pending ||
				order.PaymentStatus != PaymentStatus.Pending)
				return false;

			if ((DateTime.UtcNow - order.CreatedOnUtc).TotalMinutes < 15)
				return false;

			return true;
		}

		public void GetConfigurationRoute(out string actionName, out string controllerName, out RouteValueDictionary routeValues)
		{
			actionName = "Configure";
			controllerName = "PaymentPayStation";
			routeValues = new RouteValueDictionary()
			{
				{ "Namespaces", "Nop.Plugin.Payments.PayStation.Controllers" },
				{ "area", null },
			};
		}

		public void GetPaymentInfoRoute(out string actionName, out string controllerName, out RouteValueDictionary routeValues)
		{
			actionName = "PaymentInfo";
			controllerName = "PaymentPayStation";
			routeValues = new RouteValueDictionary()
			{
				{ "Namespaces", "Nop.Plugin.Payments.PayStation.Controllers" },
				{ "area", null },
			};
		}

		public Type GetControllerType() => typeof(PaymentPayStationController);

		public override void Install()
		{

			var scheduledTask = new Core.Domain.Tasks.ScheduleTask
			{
				Name = "PayStation Lookup Task",
				Type = "Nop.Plugin.Payments.PayStation.PayStationLookupTask, Nop.Plugin.Payments.PayStation",
				Enabled = true,
				Seconds = (60 * 60) * 3, //3 hours
			};

			scheduleTaskService.InsertTask(scheduledTask);

			settings = new PayStationPaymentSettings()
			{
				PayStationId = "610548",
				GatewayId = "CARDPAY",
				Url = "https://www.paystation.co.nz/direct/paystation.dll",
				TestMode = true,
				TaskId = scheduledTask.Id,
			};

			settingService.SaveSetting(settings);

			this.AddOrUpdatePluginLocaleResource("Plugins.Payments.PayStation.RedirectMessage", 
				"After you have confirmed your order you will be redirected to PayStation where you may enter your credit card details.");

			base.Install();
		}

		public override void Uninstall()
		{
			var scheduledTask = scheduleTaskService.GetTaskById(settings.TaskId);

			if (scheduledTask != null)
				scheduleTaskService.DeleteTask(scheduledTask);

			this.DeletePluginLocaleResource("Plugins.Payments.PayStation.RedirectMessage");
			base.Uninstall();
		}

		public bool SupportCapture => false;

		public bool SupportPartiallyRefund => false;

		public bool SupportRefund => false;

		public bool SupportVoid => false;

		public RecurringPaymentType RecurringPaymentType => RecurringPaymentType.NotSupported;

		public PaymentMethodType PaymentMethodType => PaymentMethodType.Redirection;

		public bool SkipPaymentInfo => false;

		public bool HidePaymentMethod(IList<ShoppingCartItem> cart) => false;

		public decimal GetAdditionalHandlingFee(IList<ShoppingCartItem> cart) => 0;
	}
}
