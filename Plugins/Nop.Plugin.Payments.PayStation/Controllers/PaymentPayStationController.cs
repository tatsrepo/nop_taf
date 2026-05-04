using Nop.Core;
using Nop.Core.Domain.Payments;
using Nop.Plugin.Payments.PayStation.Models;
using Nop.Services.Configuration;
using Nop.Services.Logging;
using Nop.Services.Orders;
using Nop.Services.Payments;
using Nop.Web.Framework.Controllers;
using System.Collections.Generic;
using System.Web.Mvc;

namespace Nop.Plugin.Payments.PayStation.Controllers
{
	public class PaymentPayStationController : BasePaymentController
	{
		ISettingService settingService;
		IPaymentService paymentService;
		ILogger logger;
		IWebHelper webHelper;
		PayStationPaymentSettings settings;
		PaymentSettings paymentSettings;
		IOrderService orderService;

		public PaymentPayStationController(
			ISettingService settingService,
			IPaymentService paymentService,
			ILogger logger,
			IWebHelper webHelper,
			PayStationPaymentSettings settings,
			PaymentSettings paymentSettings,
			IOrderService orderService)
		{
			this.settingService = settingService;
			this.paymentService = paymentService;
			this.logger = logger;
			this.webHelper = webHelper;
			this.settings = settings;
			this.paymentSettings = paymentSettings;
			this.orderService = orderService;
		}

		[AdminAuthorize]
		[ChildActionOnly]
		public ActionResult Configure()
		{
			var model = new ConfigurationModel
			{
				PayStationId = settings.PayStationId,
				GatewayId = settings.GatewayId,
				Url = settings.Url,
				TestMode = settings.TestMode,
				MediaId = settings.MediaId
			};
			return View("~/Plugins/Payments.PayStation/Views/PaymentPayStation/Configure.cshtml", model);
		}

		[HttpPost]
		[AdminAuthorize]
		[ChildActionOnly]
		public ActionResult Configure(ConfigurationModel model)
		{
			if (!ModelState.IsValid)
				return Configure();

			settings.PayStationId = model.PayStationId;
			settings.GatewayId = model.GatewayId;
			settings.Url = model.Url;
			settings.TestMode = model.TestMode;
			settings.MediaId = model.MediaId;
			settingService.SaveSetting(settings);
			SuccessNotification("Settings saved..");
			return View("~/Plugins/Payments.PayStation/Views/PaymentPayStation/Configure.cshtml", model);
		}

		[ChildActionOnly]
		public ActionResult PaymentInfo() => View("~/Plugins/Payments.PayStation/Views/PaymentPayStation/PaymentInfo.cshtml");

		[NonAction]
		public override IList<string> ValidatePaymentForm(FormCollection form) => new List<string>();

		[NonAction]
		public override ProcessPaymentRequest GetPaymentInfo(FormCollection form) => new ProcessPaymentRequest();

		[ValidateInput(false)]
		public ActionResult PaymentComplete(string ms)
		{
			var processor = paymentService.LoadPaymentMethodBySystemName("Payments.PayStation") as PayStationPaymentProcessor;

			if (processor == null || !processor.PluginDescriptor.Installed || !processor.IsPaymentMethodActive(paymentSettings))
				throw new NopException("PayStation module not active");

			logger.Information("PayStation: PaymentComplete notification - " + Request.RawUrl);

			var order = orderService.GetOrderByAuthorizationTransactionIdAndPaymentMethod(ms, "Payments.PayStation");

			if (order == null)
			{
				logger.Error("PayStation: Recieved PaymentComplete notification for unknown order " + ms.ToString());
				throw new NopException("Unknown PayStation order");
			}
			processor.QuickLookup(order);

			return RedirectToRoute("CheckoutCompleted", new { orderId = order.Id });
		}
	}
}