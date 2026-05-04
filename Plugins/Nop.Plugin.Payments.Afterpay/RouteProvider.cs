using Nop.Web.Framework.Mvc.Routes;
using System.Web.Mvc;
using System.Web.Routing;

namespace Nop.Plugin.Payments.Afterpay
{
	public partial class RouteProvider : IRouteProvider
	{
		public void RegisterRoutes(RouteCollection routes)
		{
			routes.MapRoute("Plugin.Payments.Afterpay.Configure",
				 "Plugins/PaymentAfterpay/Configure",
				 new { controller = "PaymentAfterpay", action = "Configure" },
				 new[] { "Nop.Plugin.Payments.Afterpay.Controllers" }
			);

			routes.MapRoute("Plugin.Payments.Afterpay.PaymentInfo",
				 "Plugins/PaymentAfterpay/PaymentInfo",
				 new { controller = "PaymentAfterpay", action = "PaymentInfo" },
				 new[] { "Nop.Plugin.Payments.Afterpay.Controllers" }
			);

			routes.MapRoute("Plugin.Payments.Afterpay.PaymentComplete",
				 "Plugins/PaymentAfterpay/PaymentComplete",
				 new { controller = "PaymentAfterpay", action = "PaymentComplete" },
				 new[] { "Nop.Plugin.Payments.Afterpay.Controllers" }
			);

			routes.MapRoute("Plugin.Payments.Afterpay.PaymentCancelled",
				 "Plugins/PaymentAfterpay/PaymentCancelled",
				 new { controller = "PaymentAfterpay", action = "PaymentCancelled" },
				 new[] { "Nop.Plugin.Payments.Afterpay.Controllers" }
			);

			routes.MapRoute("Plugin.Payments.Afterpay.RunJS",
				 "Plugins/PaymentAfterpay/RunJS",
				 new { controller = "PaymentAfterpay", action = "RunJS" },
				 new[] { "Nop.Plugin.Payments.Afterpay.Controllers" }
			);
		}

		public int Priority
		{
			get { return 0; }
		}
	}
}
