using Nop.Core;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Orders;
using Nop.Core.Domain.Payments;
using Nop.Core.Plugins;
using Nop.Plugin.Payments.Laybuy.Controllers;
using Nop.Plugin.Payments.Laybuy.LaybuyAPI;
using Nop.Plugin.Payments.Laybuy.Services;
using Nop.Services.Common;
using Nop.Services.Configuration;
using Nop.Services.Customers;
using Nop.Services.Localization;
using Nop.Services.Logging;
using Nop.Services.Orders;
using Nop.Services.Payments;
using Nop.Services.Tasks;
using System;
using System.Collections.Generic;
using System.Text;
using System.Web;
using System.Web.Helpers;
using System.Web.Routing;
using System.Web.Script.Serialization;

namespace Nop.Plugin.Payments.Laybuy
{
	public class LaybuyPaymentProcessor : BasePlugin, IPaymentMethod
	{
		LaybuyPaymentSettings settings;
		ISettingService settingService;
		IOrderService orderService;
		IOrderProcessingService orderProcessingService;
		IScheduleTaskService scheduleTaskService;
		ILogger logger;
		IWebHelper webHelper;
		HttpContextBase httpContext;
		IShoppingCartService shoppingCartService;
		IWorkContext workContext;
		ICustomerService customerService;
		string retURL;

		public LaybuyPaymentProcessor(
			LaybuyPaymentSettings settings,
			ISettingService settingService,
			IOrderService orderService,
			IOrderProcessingService orderProcessingService,
			IScheduleTaskService scheduleTaskService,
			ILogger logger,
			IWebHelper webHelper,
			HttpContextBase httpContext,
			IShoppingCartService shoppingCartService,
			IWorkContext workContext,
			ICustomerService customerService
			)
		{
			this.settings = settings;
			this.settingService = settingService;
			this.orderService = orderService;
			this.orderProcessingService = orderProcessingService;
			this.scheduleTaskService = scheduleTaskService;
			this.logger = logger;
			this.webHelper = webHelper;
			this.httpContext = httpContext;
			this.shoppingCartService = shoppingCartService;
			this.workContext = workContext;
			this.customerService = customerService;
		}

		public ProcessPaymentResult ProcessPayment(ProcessPaymentRequest processPaymentRequest)
		{
			var result = new ProcessPaymentResult()
			{
				NewPaymentStatus = PaymentStatus.Pending
			};

			Customer customer = customerService.GetCustomerById(processPaymentRequest.CustomerId);
			string FName = customer.GetAttribute<string>(SystemCustomerAttributeNames.FirstName);
			string LName = customer.GetAttribute<string>(SystemCustomerAttributeNames.LastName);
			string Phone = customer.GetAttribute<string>(SystemCustomerAttributeNames.Phone);
			if (Phone == null || Phone == string.Empty)
			{
				Phone = customer.BillingAddress.PhoneNumber;
			}
			if (FName == null || FName == string.Empty)
				result.AddError("Your First Name is required");
			if (LName == null || LName == string.Empty)
				result.AddError("Your Last Name is required");
			if (Phone == null || Phone == string.Empty)
				result.AddError("Your Phone Number is required");

			return result;
		}

		public void PostProcessPayment(PostProcessPaymentRequest postProcessPaymentRequest)
		{
			retURL = "~/Plugins/PaymentLaybuy/PaymentComplete?o={0}&status={1}&token={2}";

			// 1. Contact the Laybuy API Endpoint and get a Laybuy Token if successful
			try
			{
				RESTClient client = new RESTClient(settings.OrderEndPoint, HttpVerb.POST)
				{
					Credentials = Convert.ToBase64String(Encoding.ASCII.GetBytes(settings.MerchantCode + ':' + settings.APIKey))
				};
				string phone = postProcessPaymentRequest.Order.Customer.GetAttribute<string>(SystemCustomerAttributeNames.Phone);
				if (phone == null || phone == string.Empty)
				{
					phone = postProcessPaymentRequest.Order.Customer.BillingAddress.PhoneNumber;
				}
				OrderRequest orderRequest = new OrderRequest()
				{
					amount = decimal.Parse(postProcessPaymentRequest.Order.OrderTotal.ToString("0.00")),
					currency = settings.CurrencyCode,
					returnUrl = settings.ReturnUrl + "?o=" + postProcessPaymentRequest.Order.Id.ToString(),
					merchantReference = DateTime.UtcNow.ToString("yyyymmddTHHmmss") + '-' + postProcessPaymentRequest.Order.Id.ToString(),
					customer = new customerData
					{
						firstName = postProcessPaymentRequest.Order.Customer.GetAttribute<string>(SystemCustomerAttributeNames.FirstName),
						lastName = postProcessPaymentRequest.Order.Customer.GetAttribute<string>(SystemCustomerAttributeNames.LastName),
						email = postProcessPaymentRequest.Order.Customer.Email,
						phone = phone						
					},
					items = new List<itemsData>()
				};

				foreach (OrderItem orderItem in postProcessPaymentRequest.Order.OrderItems)
				{
					itemsData item = new itemsData()
					{
						id = orderItem.ProductId.ToString(),
						description = orderItem.Product.Name,
						quantity = orderItem.Quantity,
						price = decimal.Parse(orderItem.PriceInclTax.ToString("0.00"))
					};
					orderRequest.items.Add(item);
				}
				client.PostData = new JavaScriptSerializer().Serialize(orderRequest);
				string resp = client.MakeRequest();
				OrderResponse response = Json.Decode<OrderResponse>(resp);

				if (response.result.ToUpper() == "SUCCESS")
				{
					if (response.token != null && response.token.Length > 0)
					{
						postProcessPaymentRequest.Order.OrderNotes.Add(new OrderNote
						{
							DisplayToCustomer = false,
							CreatedOnUtc = DateTime.UtcNow,
							Note = "Received URL from Laybuy\r\n" + response.paymentUrl,
						});

						// url with the token attached and encoded is returned by the web service
						// Redirect the client to the token
						httpContext.Response.Redirect(response.paymentUrl);
					}
					else
					{
						logger.Error(String.Format("Error: Could not initiate transaction for Order #{0}", postProcessPaymentRequest.Order.Id));
						httpContext.Response.Redirect(string.Format(retURL, postProcessPaymentRequest.Order.Id, "ERROR", "Could not initiate transaction"), true);
					}
				}
				else
				{
					logger.Error(String.Format("Error response from Laybuy EndPoint on Order #{0}. Error Message: {1} Please try again.", postProcessPaymentRequest.Order.Id, response.error));
					httpContext.Response.Redirect(string.Format(retURL, postProcessPaymentRequest.Order.Id, response.result.ToUpper(), response.error), true);
				}
			}
			catch (Exception ex)
			{
				logger.Error("Laybuy: Error in PostProcessPayment", ex);
				httpContext.Response.Redirect(string.Format(retURL, postProcessPaymentRequest.Order.Id, "ERROR", "Error in Laybuy PostProcessPayment"), true);
			}
		}

		internal Order HandleResponse(int orderId, string token)
		{
			// 2. Contact the Laybuy API Endpoint and get a Laybuy Id
			try
			{
				logger.Information("Laybuy: Executing HandleResponse");
				Order order = null;

				RESTClient client = new RESTClient(settings.ConfirmEndPoint, HttpVerb.POST)
				{
					Credentials = Convert.ToBase64String(Encoding.ASCII.GetBytes(settings.MerchantCode + ':' + settings.APIKey))
				};
				ConfirmOrderRequest confirmOrder = new ConfirmOrderRequest
				{
					token = token
				};

				client.PostData = new JavaScriptSerializer().Serialize(confirmOrder);
				string resp = client.MakeRequest();
				ConfirmOrderResponse response = Json.Decode<ConfirmOrderResponse>(resp);

				if (response.result.ToUpper() != "SUCCESS")
				{
					throw new Exception(String.Format("Error getting transaction details. Error Message: {0} Please try again.", response.error));
				}
				else if (response.orderId != 0)
				{
					//update the merchant db with the transaction details
					order = orderService.GetOrderById(orderId);
					order.AuthorizationTransactionId = response.orderId.ToString();
					order.AuthorizationTransactionCode = "Laybuy";
					order.PaidDateUtc = DateTime.UtcNow;
					StringBuilder orderNotes = new StringBuilder();
					orderNotes.AppendLine("Laybuy transaction details");
					orderNotes.AppendLine("Laybuy OrderId : " + response.orderId);
					order.OrderNotes.Add(new OrderNote()
					{
						Note = orderNotes.ToString(),
						DisplayToCustomer = true,
						CreatedOnUtc = DateTime.UtcNow
					});
					orderService.UpdateOrder(order);
					orderProcessingService.MarkOrderAsPaid(order);
				}
				return order;
			}
			catch (Exception ex)
			{				logger.Error("Laybuy: Error in HandleResponse", ex);
				throw ex;
			}
		}

		public decimal GetAdditionalHandlingFee(IList<ShoppingCartItem> cart)
		{
			return 0;
		}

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

			if (order.OrderStatus != OrderStatus.Pending || order.PaymentStatus != PaymentStatus.Pending)
				return false;

			if ((DateTime.UtcNow - order.CreatedOnUtc).TotalMinutes < 1)
				return false;

			return true;
		}

		public void GetConfigurationRoute(out string actionName, out string controllerName, out RouteValueDictionary routeValues)
		{
			actionName = "Configure";
			controllerName = "PaymentLaybuy";
			routeValues = new RouteValueDictionary()
			{
				{ "Namespaces", "Nop.Plugin.Payments.Laybuy.Controllers" }, { "area", null },
			};
		}

		public void GetPaymentInfoRoute(out string actionName, out string controllerName, out RouteValueDictionary routeValues)
		{
			actionName = "PaymentInfo";
			controllerName = "PaymentLaybuy";
			routeValues = new RouteValueDictionary()
			{
				{ "Namespaces", "Nop.Plugin.Payments.Laybuy.Controllers" }, { "area", null },
			};
		}

		public Type GetControllerType()
		{
			return typeof(PaymentLaybuyController);
		}

		public override void Install()
		{
			var scheduledTask = new Core.Domain.Tasks.ScheduleTask
			{
				Name = "Laybuy Timeout Task",
				Type = "Nop.Plugin.Payments.Laybuy.LaybuyTimeoutTask, Nop.Plugin.Payments.Laybuy",
				Enabled = true,
				Seconds = 3600,
			};

			scheduleTaskService.InsertTask(scheduledTask);

			settings = new LaybuyPaymentSettings()
			{
				CurrencyCode = "NZD",
				MerchantCode = "100029",
				APIKey = "C8JptPZ1voTJVhABMB1VkoUiDneDmwjpnRCawo1Wzu4xVCfQEIAy4ActEwca9Oe5",
				OrderEndPoint = "https://sandbox-api.laybuy.com/order/create",
				ReturnUrl = "https://localhost:8024/Plugins/PaymentLaybuy/PaymentComplete",
				ConfirmEndPoint = "https://sandbox-api.laybuy.com/order/confirm",
				PurgeAfter = 5,
				TaskId = scheduledTask.Id,
			};
			settingService.SaveSetting(settings);
			this.AddOrUpdatePluginLocaleResource("Plugins.Payments.Laybuy.RedirectMessage", "After you have confirmed your order you will be redirected to Laybuy™ secure site.");
			base.Install();
		}

		public override void Uninstall()
		{

			var scheduledTask = scheduleTaskService.GetTaskById(settings.TaskId);

			if (scheduledTask != null)
				scheduleTaskService.DeleteTask(scheduledTask);

			this.DeletePluginLocaleResource("Plugins.Payments.Laybuy.RedirectMessage");
			settingService.DeleteSetting<LaybuyPaymentSettings>();
			base.Uninstall();
		}

		public bool HidePaymentMethod(IList<ShoppingCartItem> cart)
		{
			return false;
		}

		public bool SupportCapture
		{
			get { return false; }
		}

		public bool SupportPartiallyRefund
		{
			get { return false; }
		}

		public bool SupportRefund
		{
			get { return false; }
		}

		public bool SupportVoid
		{
			get { return false; }
		}

		public RecurringPaymentType RecurringPaymentType
		{
			get { return RecurringPaymentType.NotSupported; }
		}

		public PaymentMethodType PaymentMethodType
		{
			get { return PaymentMethodType.Redirection; }
		}

		public bool SkipPaymentInfo
		{
			get { return false; }
		}
	}

	public class LaybuyException : Exception
	{
		internal LaybuyException(string message) : base(message)
		{ }
	}
}
