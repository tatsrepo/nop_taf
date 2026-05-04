using Nop.Core;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Orders;
using Nop.Core.Domain.Payments;
using Nop.Plugin.Payments.Laybuy.Models;
using Nop.Services.Common;
using Nop.Services.Configuration;
using Nop.Services.Logging;
using Nop.Services.Orders;
using Nop.Services.Payments;
using Nop.Web.Framework.Controllers;
using System;
using System.Collections.Generic;
using System.Text;
using System.Web.Mvc;

namespace Nop.Plugin.Payments.Laybuy.Controllers
{
	public class PaymentLaybuyController : BasePaymentController
	{
		ISettingService settingService;
		IPaymentService paymentService;
		ILogger logger;
		IWebHelper webHelper;
		LaybuyPaymentSettings settings;
		PaymentSettings paymentSettings;
		IOrderService orderService;
		IOrderProcessingService orderProcessingService;
		IShoppingCartService shoppingCartService;
		IWorkContext workContext;

		public PaymentLaybuyController(
			ISettingService settingService,
			IPaymentService paymentService,
			ILogger logger,
			IWebHelper webHelper,
			LaybuyPaymentSettings settings,
			PaymentSettings paymentSettings,
			IOrderService orderService,
			IOrderProcessingService orderProcessingService,
			IShoppingCartService shoppingCartService,
			IWorkContext workContext)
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
				OrderEndPoint = settings.OrderEndPoint,
				ReturnUrl = settings.ReturnUrl,
				ConfirmEndPoint = settings.ConfirmEndPoint,
				PurgeAfter = settings.PurgeAfter,
				TaskIdId = settings.TaskId,
				MediaId = settings.MediaId //WDV032
			};
			return View("~/Plugins/Payments.Laybuy/Views/PaymentLaybuy/Configure.cshtml", model);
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
			settings.OrderEndPoint = model.OrderEndPoint;
			settings.ReturnUrl = model.ReturnUrl;
			settings.ConfirmEndPoint = model.ConfirmEndPoint;
			settings.MediaId = model.MediaId; //WDV032
			settings.PurgeAfter = model.PurgeAfter;
			settings.TaskId = model.TaskIdId;
			settingService.SaveSetting(settings);
			SuccessNotification("Settings saved..");
			return View("~/Plugins/Payments.Laybuy/Views/PaymentLaybuy/Configure.cshtml", model);
		}

		[ChildActionOnly]
		public ActionResult PaymentInfo()
		{
			return View("~/Plugins/Payments.Laybuy/Views/PaymentLaybuy/PaymentInfo.cshtml");
		}

		[NonAction]
		public override IList<string> ValidatePaymentForm(FormCollection form)
		{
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
				errors.Add("Your First Name is required! Please update your Account.");
			if (LName == null || LName == string.Empty)
				errors.Add("Your Last Name is required! Please update your Account.");
			if (Phone == null || Phone == string.Empty)
				errors.Add("Your Phone Number is required! Please update your Account.");

			return errors;
		}

		[NonAction]
		public override ProcessPaymentRequest GetPaymentInfo(FormCollection form)
		{
			return new ProcessPaymentRequest();
		}

		[ValidateInput(false)]
		public ActionResult PaymentComplete(int? o, string status, string token)
		{
			var processor = paymentService.LoadPaymentMethodBySystemName("Payments.Laybuy") as LaybuyPaymentProcessor;
			if (processor == null || !processor.PluginDescriptor.Installed || !processor.IsPaymentMethodActive(paymentSettings))
			{ 
				throw new NopException("Laybuy module not active");
			}

			if (status.ToUpper() != "SUCCESS")
			{
				if (status.ToUpper() == "CANCELLED")
				{
					PaymentCancelled(o.Value);
					logger.Information("Laybuy: Laybuy Cancelled order #" + o.ToString());
					return RedirectToRoute("CheckoutCancelled", new { orderId = o.Value });
				}
				else
				{
					logger.Information("Laybuy: Laybuy Failed order #" + o.ToString());
					PaymentFailure(o.Value, status, token);
					//processor.OrderFailure(o.Value, status);
					return RedirectToRoute("CheckoutFailure", new { orderId = o.Value });
				}
			}
			logger.Information("Laybuy: LaybuyComplete notification for order" + o.ToString());
			var order = processor.HandleResponse(o.Value, token);

			if (order == null)
				return HttpNotFound();

			return RedirectToRoute("CheckoutCompleted", new { orderId = order.Id });
		}

		private void PaymentCancelled(int orderId)
		{
			Order order = orderService.GetOrderById(orderId);
			if (order != null)
			{
				StringBuilder orderNotes = new StringBuilder();
				orderNotes.AppendLine("Laybuy Transaction was Cancelled.");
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

		private void PaymentFailure(int orderId, string status, string msg)
		{
			Order order = orderService.GetOrderById(orderId);
			if (order != null)
			{
				StringBuilder orderNotes = new StringBuilder();
				orderNotes.AppendLine("Laybuy Transaction Failed.");
				orderNotes.AppendLine("Status : " + status);
				orderNotes.AppendLine("Message : " + msg);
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
	}
}
