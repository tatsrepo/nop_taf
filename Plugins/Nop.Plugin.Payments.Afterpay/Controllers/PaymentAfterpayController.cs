using Nop.Core;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Orders;
using Nop.Core.Domain.Payments;
using Nop.Plugin.Payments.Afterpay.Models;
using Nop.Services.Common;
using Nop.Services.Configuration;
using Nop.Services.Logging;
using Nop.Services.Orders;
using Nop.Services.Payments;
using Nop.Web.Framework.Controllers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web.Mvc;

namespace Nop.Plugin.Payments.Afterpay.Controllers
{
	public class PaymentAfterpayController : BasePaymentController
	{
		ISettingService settingService;
		IPaymentService paymentService;
		ILogger logger;
		IWebHelper webHelper;
		AfterpayPaymentSettings settings;
		PaymentSettings paymentSettings;
		IOrderService orderService;
		IOrderProcessingService orderProcessingService;
		IShoppingCartService shoppingCartService;
		IWorkContext workContext;
		IOrderTotalCalculationService orderTotalCalculationService; //WDV027

		public PaymentAfterpayController(
			ISettingService settingService,
			IPaymentService paymentService,
			ILogger logger,
			IWebHelper webHelper,
			AfterpayPaymentSettings settings,
			PaymentSettings paymentSettings,
			IOrderService orderService,
			IOrderProcessingService orderProcessingService,
			IShoppingCartService shoppingCartService,
			IWorkContext workContext,
			IOrderTotalCalculationService orderTotalCalculationService)
		{
			this.settingService = settingService;
			this.paymentService = paymentService;
			this.logger = logger;
			this.webHelper = webHelper;
			this.settings = settings;
			this.paymentSettings = paymentSettings;
			this.orderService = orderService;
			this.orderProcessingService = orderProcessingService;
			this.shoppingCartService = shoppingCartService;
			this.workContext = workContext;
			this.orderTotalCalculationService = orderTotalCalculationService;
		}

		[AdminAuthorize]
		[ChildActionOnly]
		public ActionResult Configure()
		{
			var model = new ConfigurationModel
			{
				CurrencyCode = settings.CurrencyCode,
				MerchantCode = settings.MerchantCode,
				APIKey = settings.APIKey,
				APIEndPoint = settings.APIEndPoint,
				ConfirmUrl = settings.ConfirmUrl,
				CancelUrl = settings.CancelUrl,
				PurgeAfter = settings.PurgeAfter,
				TaskIdId = settings.TaskId,
				JSSource = settings.JSSource, //WDV027
				MinLimit = settings.MinLimit, //WDV027
				MaxLimit = settings.MaxLimit, //WDV027
				LearnMore = settings.LearnMore,//WDV027
				TandC = settings.TandC, //WDV027
				MediaId = settings.MediaId //WDV032
			};
			return View("~/Plugins/Payments.Afterpay/Views/PaymentAfterpay/Configure.cshtml", model);
		}

		[HttpPost]
		[AdminAuthorize]
		[ChildActionOnly]
		public ActionResult Configure(ConfigurationModel model)
		{
			if (!ModelState.IsValid)
				return Configure();

			settings.CurrencyCode = model.CurrencyCode;
			settings.MerchantCode = model.MerchantCode;
			settings.APIKey = model.APIKey;
			settings.APIEndPoint = model.APIEndPoint;
			settings.ConfirmUrl = model.ConfirmUrl;
			settings.CancelUrl = model.CancelUrl;
			settings.PurgeAfter = model.PurgeAfter;
			settings.JSSource = model.JSSource; //WDV027
			settings.MinLimit = model.MinLimit; //WDV027
			settings.MaxLimit = model.MaxLimit; //WDV027
			settings.LearnMore = model.LearnMore;//WDV027
			settings.TandC = model.TandC;//WDV027
			settings.MediaId = model.MediaId; //WDV032
			settingService.SaveSetting(settings);
			model.TaskIdId = settings.TaskId;
			SuccessNotification("Settings saved..");
			return View("~/Plugins/Payments.Afterpay/Views/PaymentAfterpay/Configure.cshtml", model);
		}

		[ChildActionOnly]
		public ActionResult PaymentInfo()
		{
			var cart = workContext.CurrentCustomer.ShoppingCartItems
				.Where(sci => sci.ShoppingCartType == ShoppingCartType.ShoppingCart)
				.ToList();

			decimal? orderTotal = orderTotalCalculationService.GetShoppingCartTotal(cart);
			double inst = Math.Round((double)orderTotal.Value * .25, 2);
			double i4 = (double)orderTotal.Value - (inst * 3);

			InstallmentModel model = new InstallmentModel
			{
				Inst1 = inst.ToString(),
				Inst2 = inst.ToString(),
				Inst3 = inst.ToString(),
				Inst4 = ((double)orderTotal.Value - (inst * 3)).ToString(),
				Id1 = "Today",
				Id2 = String.Format("{0:ddd, MMM d, yyyy}", DateTime.Now.AddDays(14)),
				Id3 = String.Format("{0:ddd, MMM d, yyyy}", DateTime.Now.AddDays(28)),
				Id4 = String.Format("{0:ddd, MMM d, yyyy}", DateTime.Now.AddDays(42)),
				MinOrder = settings.MinLimit.ToString(),
				MaxOrder = settings.MaxLimit.ToString(),
				LearnMore = settings.LearnMore,
				TandC = settings.TandC
			};
			return View("~/Plugins/Payments.Afterpay/Views/PaymentAfterpay/PaymentInfo.cshtml", model);
		}

		[NonAction]
		public override IList<string> ValidatePaymentForm(FormCollection form)
		{
			const string k_required = "Your {0} is required! Please update your Account.";
			List<string> errors = new List<string>();
			Customer customer = workContext.CurrentCustomer;
			string FName = customer.GetAttribute<string>(SystemCustomerAttributeNames.FirstName);
			string LName = customer.GetAttribute<string>(SystemCustomerAttributeNames.LastName);
			string Phone = customer.GetAttribute<string>(SystemCustomerAttributeNames.Phone);
			if (Phone == null || Phone == string.Empty)
			{
				Phone = customer.BillingAddress.PhoneNumber;
			}
			if (FName == null || FName == string.Empty)
				errors.Add(String.Format(k_required, "First Name"));
			if (LName == null || LName == string.Empty)
				errors.Add(String.Format(k_required, "Last Name"));
			if (Phone == null || Phone == string.Empty)
				errors.Add(String.Format(k_required, "Phone Number"));

			return errors;
		}

		[NonAction]
		public override ProcessPaymentRequest GetPaymentInfo(FormCollection form)
		{
			return new ProcessPaymentRequest();
		}

		[ValidateInput(false)]
		public ActionResult PaymentComplete(string status, string orderToken, string o)
		{
			var processor = paymentService.LoadPaymentMethodBySystemName("Payments.Afterpay") as AfterpayPaymentProcessor;
			if (processor == null || !processor.PluginDescriptor.Installed || !processor.IsPaymentMethodActive(paymentSettings))
			{
				throw new NopException("Afterpay module not active");
			}

			logger.Information(string.Format("Afterpay: AfterpayComplete Response status: {0}, token: {1}", status, orderToken));

			//WDV027-Start
			if (status.ToLower().Equals("error"))
			{
				int orderId = 0;
				Int32.TryParse(o, out orderId);

				CancelPayment(orderId);
				return RedirectToRoute("CheckoutCancelled", new { orderId });
			}
			//WDV027-End

			Order order = processor.HandleResponse(orderToken, "payments/capture");
			if (order == null)
				throw new NopException("Afterpay Complete Error --> Could not get Order");

			if (order.PaymentStatus != PaymentStatus.Paid)
			{
				CancelPayment(order.Id);
				return RedirectToRoute("CheckoutCancelled", new { orderId = order.Id });
			}
			return RedirectToRoute("CheckoutCompleted", new { orderId = order.Id });
		}

		[ValidateInput(false)]
		public ActionResult PaymentCancelled(string status, string orderToken)
		{
			var processor = paymentService.LoadPaymentMethodBySystemName("Payments.Afterpay") as AfterpayPaymentProcessor;
			if (processor == null || !processor.PluginDescriptor.Installed || !processor.IsPaymentMethodActive(paymentSettings))
			{
				throw new NopException("Afterpay module not active");
			}

			logger.Information(string.Format("Afterpay: AfterpayCancelled Response status: {0} token: {1}", status, orderToken));
			var order = processor.HandleResponse(orderToken, "orders/token:" + orderToken);

			if (order == null)
				throw new NopException("Afterpay Cancelled Error --> Could not get Order");

			CancelPayment(order.Id);
			return RedirectToRoute("CheckoutCancelled", new { orderId = order.Id });
		}

		private void CancelPayment(int orderId)
		{
			Order order = orderService.GetOrderById(orderId);
			if (order != null)
			{
				StringBuilder orderNotes = new StringBuilder();
				orderNotes.AppendLine("Afterpay Transaction was Cancelled.");
				order.OrderNotes.Add(new OrderNote()
				{
					Note = orderNotes.ToString(),
					DisplayToCustomer = true,
					CreatedOnUtc = DateTime.UtcNow
				});
				orderService.UpdateOrder(order);
				orderProcessingService.CancelOrder(order, false);
				AddBackToCart(order);
			}
		}

		private void PaymentFailure(int orderId, string status)
		{
			Order order = orderService.GetOrderById(orderId);
			if (order != null)
			{
				StringBuilder orderNotes = new StringBuilder();
				orderNotes.AppendLine("Afterpay Transaction Failed.");
				orderNotes.AppendLine("Status : " + status);
				order.OrderNotes.Add(new OrderNote()
				{
					Note = orderNotes.ToString(),
					DisplayToCustomer = true,
					CreatedOnUtc = DateTime.UtcNow
				});
				orderService.UpdateOrder(order);
				orderProcessingService.CancelOrder(order, false);
				AddBackToCart(order);
			}
		}

		private void AddBackToCart(Order order)
		{
			foreach (var item in order.OrderItems)
			{
				shoppingCartService.AddToCart(
					order.Customer,
					item.Product,
					ShoppingCartType.ShoppingCart,
					order.StoreId,
					attributesXml: item.AttributesXml,
					quantity: item.Quantity);
			}
		}

		[ValidateInput(false)]
		public ActionResult RunJS(string token)
		{
			TokenModel model = new TokenModel
			{
				token = token
			};
			ViewData["JScript"] = settings.JSSource; //WDV027
			return View("~/Plugins/Payments.Afterpay/Views/PaymentAfterpay/RunJS.cshtml", model);
		}
	}
}