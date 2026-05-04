using Nop.Core;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Orders;
using Nop.Core.Domain.Payments;
using Nop.Core.Plugins;
using Nop.Plugin.Payments.Afterpay.Controllers;
using Nop.Plugin.Payments.Afterpay.AfterpayAPI;
using Nop.Plugin.Payments.Afterpay.Services;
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
using Nop.Services.Directory;

namespace Nop.Plugin.Payments.Afterpay
{
	public class AfterpayPaymentProcessor : BasePlugin, IPaymentMethod
	{
		AfterpayPaymentSettings settings;
		ISettingService settingService;
		IOrderService orderService;
		IOrderProcessingService orderProcessingService;
		IScheduleTaskService scheduleTaskService;
		ILogger logger;
		IWebHelper webHelper;
		HttpContextBase httpContext;
		IShoppingCartService shoppingCartService;
		ICustomerService customerService;
		ICountryService countryService;
		IWorkContext workContext;
		string retURL;

		public AfterpayPaymentProcessor(
			AfterpayPaymentSettings settings,
			ISettingService settingService,
			IOrderService orderService,
			IOrderProcessingService orderProcessingService,
			IScheduleTaskService scheduleTaskService,
			ILogger logger,
			IWebHelper webHelper,
			HttpContextBase httpContext,
			IShoppingCartService shoppingCartService,
			ICustomerService customerService,
			ICountryService countryService,
			IWorkContext workContext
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
			this.customerService = customerService;
			this.countryService = countryService;
			this.workContext = workContext;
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
				Phone = customer.BillingAddress.PhoneNumber;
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
			retURL = "~/Plugins/PaymentAfterpay/PaymentComplete?o={0}&status={1}";

			// 1. Contact the Afterpay API Endpoint and get an Afterpay Token if successful
			try
			{
				RESTClient client = new RESTClient()
				{
					EndPoint = settings.APIEndPoint,
					Method = HttpVerb.POST,
					ContentType = "application/json",
					Credentials = Convert.ToBase64String(Encoding.ASCII.GetBytes(settings.MerchantCode + ':' + settings.APIKey)),
					MerchantCode = settings.MerchantCode
				};

				//WDV028 - Start
				List<Discount> discounts = new List<Discount>();

				if (postProcessPaymentRequest.Order.GiftCardUsageHistory.Count > 0)
				{
					foreach (GiftCardUsageHistory gcHistory in postProcessPaymentRequest.Order.GiftCardUsageHistory)
					{
						if (gcHistory.UsedWithOrderId == postProcessPaymentRequest.Order.Id)
						{
							discounts.Add(new Discount
							{
								displayName = gcHistory.GiftCard.GiftCardCouponCode,
								amount = new Money
								{
									amount = decimal.Parse(gcHistory.UsedValue.ToString("0.00")),
									currency = settings.CurrencyCode
								}
							});
						}
					}
				}

				if (postProcessPaymentRequest.Order.OrderDiscount > 0)
				{
					foreach (Core.Domain.Discounts.DiscountUsageHistory usageHistory in postProcessPaymentRequest.Order.DiscountUsageHistory)
					{
						if (usageHistory.OrderId == postProcessPaymentRequest.Order.Id)
						{
							discounts.Add(new Discount
							{
								displayName = usageHistory.Discount.CouponCode.Trim() + " " + usageHistory.Discount.Name.Trim(),
								amount = new Money
								{
									amount = decimal.Parse(postProcessPaymentRequest.Order.OrderDiscount.ToString("0.00")),
									currency = settings.CurrencyCode
								}
							});
						}
					}
				}
				//WDV028 - End
				string bCCode, bState, sCCode, sState;
				bState = sState = "Other";
				bCCode = sCCode = "NZ";

				if (postProcessPaymentRequest.Order.BillingAddress.StateProvince != null)
					bState = postProcessPaymentRequest.Order.BillingAddress.StateProvince.Name;

				if (postProcessPaymentRequest.Order.ShippingAddress.StateProvince != null)
					sState = postProcessPaymentRequest.Order.ShippingAddress.StateProvince.Name;

				if (postProcessPaymentRequest.Order.BillingAddress.CountryId.HasValue)
					bCCode = countryService.GetCountryById(postProcessPaymentRequest.Order.BillingAddress.CountryId.Value).TwoLetterIsoCode;

				if (postProcessPaymentRequest.Order.ShippingAddress.CountryId.HasValue)
					sCCode = countryService.GetCountryById(postProcessPaymentRequest.Order.ShippingAddress.CountryId.Value).TwoLetterIsoCode;

				OrderRequest orderRequest = new OrderRequest()
				{
					totalAmount = new Money
					{
						amount = decimal.Parse(postProcessPaymentRequest.Order.OrderTotal.ToString("0.00")),
						currency = settings.CurrencyCode
					},
					shippingAmount = new Money
					{
						amount = decimal.Parse(postProcessPaymentRequest.Order.OrderShippingExclTax.ToString("0.00")),
						currency = settings.CurrencyCode
					},
					taxAmount = new Money
					{
						amount = decimal.Parse(postProcessPaymentRequest.Order.OrderTax.ToString("0.00")),
						currency = settings.CurrencyCode
					},
					consumer = new Consumer
					{
						phoneNumber = postProcessPaymentRequest.Order.Customer.BillingAddress.PhoneNumber,
						givenNames = postProcessPaymentRequest.Order.BillingAddress.FirstName,
						surname = postProcessPaymentRequest.Order.BillingAddress.LastName,
						email = postProcessPaymentRequest.Order.BillingAddress.Email
					},
					billing = new Contact
					{
						line1 = postProcessPaymentRequest.Order.BillingAddress.Address1,
						line2 = postProcessPaymentRequest.Order.BillingAddress.Address2,
						postcode = postProcessPaymentRequest.Order.BillingAddress.ZipPostalCode,
						name = postProcessPaymentRequest.Order.BillingAddress.FirstName + " " + postProcessPaymentRequest.Order.BillingAddress.LastName,
						phoneNumber = postProcessPaymentRequest.Order.BillingAddress.PhoneNumber,
						suburb = postProcessPaymentRequest.Order.BillingAddress.City,
						state = bState,
						countryCode = bCCode
					},
					shipping = new Contact
					{
						line1 = postProcessPaymentRequest.Order.ShippingAddress.Address1,
						line2 = postProcessPaymentRequest.Order.ShippingAddress.Address2,
						postcode = postProcessPaymentRequest.Order.ShippingAddress.ZipPostalCode,
						name = postProcessPaymentRequest.Order.ShippingAddress.FirstName + " " + postProcessPaymentRequest.Order.ShippingAddress.LastName,
						phoneNumber = postProcessPaymentRequest.Order.ShippingAddress.PhoneNumber,
						suburb = postProcessPaymentRequest.Order.ShippingAddress.City,
						state = sState,
						countryCode = sCCode
					},
					merchant = new Redirect
					{
						redirectConfirmUrl = settings.ConfirmUrl,
						redirectCancelUrl = settings.CancelUrl
					},
					merchantReference = postProcessPaymentRequest.Order.Id.ToString(),
					discounts = discounts, //WDV028
					items = new List<Item>()
				};

				foreach (OrderItem orderItem in postProcessPaymentRequest.Order.OrderItems)
				{
					Money price = new Money
					{
						amount = decimal.Parse(orderItem.UnitPriceExclTax.ToString("0.00")),
						currency = settings.CurrencyCode
					};
					Item item = new Item()
					{
						name = orderItem.Product.Name,
						sku = orderItem.Product.Sku,
						quantity = orderItem.Quantity,
						price = price
					};
					orderRequest.items.Add(item);
				}
				client.PostData = new JavaScriptSerializer().Serialize(orderRequest);
				logger.Information(string.Format("Afterpay: Send data packet: {0}", client.PostData));
				string resp = client.MakeRequest("orders");
				OrderResponse orderResponse = Json.Decode<OrderResponse>(resp);
				if (orderResponse.token != null)
				{
					postProcessPaymentRequest.Order.OrderNotes.Add(new OrderNote
					{
						DisplayToCustomer = false,
						CreatedOnUtc = DateTime.UtcNow,
						Note = string.Format("Response from Afterpay -> Token: {0}, Expires: {1}", orderResponse.token, orderResponse.expires),
					});
				}
				else
				{
					logger.Error(string.Format("Error: Could not initiate transaction for Order #{0}", postProcessPaymentRequest.Order.Id));
					httpContext.Response.Redirect(string.Format(retURL, postProcessPaymentRequest.Order.Id, "ERROR", "Could not initiate transaction"), true);
				}
				workContext.CurrentCustomer.ShippingAddress.FaxNumber = postProcessPaymentRequest.Order.OrderGuid.ToString("N");
				customerService.UpdateCustomer(workContext.CurrentCustomer);
				httpContext.Response.Redirect("/Plugins/PaymentAfterpay/RunJS?token=" + orderResponse.token, true);
			}
			catch (Exception ex)
			{
				logger.Error(string.Format("Afterpay: Error in PostProcessPayment {0}", ex.Message));
				httpContext.Response.Redirect(string.Format(retURL, postProcessPaymentRequest.Order.Id, "ERROR", "Error in Afterpay PostProcessPayment"), true);
			}
		}

		internal Order HandleResponse(string token, string func)
		{
			// 2. Contact the Afterpay API Endpoint and get an Afterpay Id
			Order order = null;
			try
			{
				logger.Information("Afterpay: Executing HandleResponse");

				if (token.Length != 0)
				{
					RESTClient client = new RESTClient()
					{
						EndPoint = settings.APIEndPoint,
						Method = HttpVerb.POST,
						ContentType = "application/json",
						Credentials = Convert.ToBase64String(Encoding.ASCII.GetBytes(settings.MerchantCode + ':' + settings.APIKey)),
						MerchantCode = settings.MerchantCode
					};

					PaymentRequest paymentRequest = new PaymentRequest
					{
						token = token
					};

					client.PostData = new JavaScriptSerializer().Serialize(paymentRequest);
					string resp = client.MakeRequest(func);
					PaymentResponse paymentResponse = Json.Decode<PaymentResponse>(resp);

					if (paymentResponse != null)
					{
						int oId = 0;
						Int32.TryParse(paymentResponse.merchantReference, out oId);

						order = orderService.GetOrderById(oId);
						order.AuthorizationTransactionId = paymentResponse.id;
						order.AuthorizationTransactionCode = "Afterpay";
						order.PaidDateUtc = DateTime.UtcNow;
						StringBuilder orderNotes = new StringBuilder();
						orderNotes.AppendLine("Afterpay Transaction Details");
						orderNotes.AppendLine("Created : " + paymentResponse.created);
						orderNotes.AppendLine("Reference : " + paymentResponse.id);
						if (paymentResponse.events.Count > 0)
						{
							orderNotes.AppendLine("Events");
							foreach (PaymentEvent evt in paymentResponse.events)
							{
								orderNotes.AppendLine("Created : " + evt.created);
								orderNotes.AppendLine("Type : " + evt.type);
							}
						}

						order.OrderNotes.Add(new OrderNote()
						{
							Note = orderNotes.ToString(),
							DisplayToCustomer = true,
							CreatedOnUtc = DateTime.UtcNow
						});
						orderService.UpdateOrder(order);

						if (paymentResponse.status.ToUpper().Equals("APPROVED"))
						{
							orderProcessingService.MarkOrderAsPaid(order);
						}
					}
				}
			}
			catch
			{
				if (workContext.CurrentCustomer != null)
				{
					order = orderService.GetOrderByGuid(new Guid(workContext.CurrentCustomer.ShippingAddress.FaxNumber));
					workContext.CurrentCustomer.ShippingAddress.FaxNumber = null;
					customerService.UpdateCustomer(workContext.CurrentCustomer);
				}
			}
			return order;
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
			controllerName = "PaymentAfterpay";
			routeValues = new RouteValueDictionary()
			{
				{ "Namespaces", "Nop.Plugin.Payments.Afterpay.Controllers" }, { "area", null },
			};
		}

		public void GetPaymentInfoRoute(out string actionName, out string controllerName, out RouteValueDictionary routeValues)
		{
			actionName = "PaymentInfo";
			controllerName = "PaymentAfterpay";
			routeValues = new RouteValueDictionary()
			{
				{ "Namespaces", "Nop.Plugin.Payments.Afterpay.Controllers" }, { "area", null },
			};
		}

		public Type GetControllerType()
		{
			return typeof(PaymentAfterpayController);
		}

		public override void Install()
		{
			var scheduledTask = new Core.Domain.Tasks.ScheduleTask
			{
				Name = "Afterpay Timeout Task",
				Type = "Nop.Plugin.Payments.Afterpay.AfterpayTimeoutTask, Nop.Plugin.Payments.Afterpay",
				Enabled = true,
				Seconds = 3600,
			};
			scheduleTaskService.InsertTask(scheduledTask);

			settings = new AfterpayPaymentSettings()
			{
				CurrencyCode = "NZD",
				MerchantCode = "33781",
				APIKey = "c7aee1b096f04ab881fb886271baa375c749b706d7aad0bcf08aeb7207daa34d562109a6ee4c0b68df2671aaf98f1c93b0230e74f9d2c6ba9e7ff272d4a1eb22",
				APIEndPoint = "https://api-sandbox.afterpay.com/v1/",
				ConfirmUrl = "https://localhost:8024/Plugins/PaymentAfterpay/PaymentComplete",
				CancelUrl = "https://sandbox-api.Afterpay.com/order/confirm",
				JSSource = "https://portal-sandbox.afterpay.com/afterpay.js",
				LearnMore = "https://www.afterpay.com/en-NZ/index",
				TandC = "https://www.afterpay.com/en-NZ/terms",
				PurgeAfter = 5,
				TaskId = scheduledTask.Id,
			};
			settingService.SaveSetting(settings);
			this.AddOrUpdatePluginLocaleResource("Plugins.Payments.Afterpay.RedirectMessage", "After you have confirmed your order, you will be redirected to Afterpay™ secure site.");
			base.Install();
		}

		public override void Uninstall()
		{

			var scheduledTask = scheduleTaskService.GetTaskById(settings.TaskId);

			if (scheduledTask != null)
				scheduleTaskService.DeleteTask(scheduledTask);

			this.DeletePluginLocaleResource("Plugins.Payments.Afterpay.RedirectMessage");
			settingService.DeleteSetting<AfterpayPaymentSettings>();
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

	public class AfterpayException : Exception
	{
		internal AfterpayException(string message) : base(message)
		{ }
	}
}
