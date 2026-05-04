using System.Web.Mvc;
using System.Web.Routing;
using Nop.Web.Framework.Mvc.Routes;

namespace Nop.Plugin.Payments.PayStation
{
	public partial class RouteProvider : IRouteProvider
	{
		public void RegisterRoutes(RouteCollection routes)
		{
			routes.MapRoute("Plugin.Payments.PayStation.Configure",
				 "Plugins/PaymentPayStation/Configure",
				 new { controller = "PaymentPayStation", action = "Configure" },
				 new[] { "Nop.Plugin.Payments.PayStation.Controllers" }
			);

			routes.MapRoute("Plugin.Payments.PayStation.PaymentInfo",
				 "Plugins/PaymentPayStation/PaymentInfo",
				 new { controller = "PaymentPayStation", action = "PaymentInfo" },
				 new[] { "Nop.Plugin.Payments.PayStation.Controllers" }
			);

			routes.MapRoute("Plugin.Payments.PayStation.PaymentComplete",
				 "Plugins/PaymentPayStation/PaymentComplete",
				 new { controller = "PaymentPayStation", action = "PaymentComplete" },
				 new[] { "Nop.Plugin.Payments.PayStation.Controllers" }
			);

			//required so that while taf is being changed over to new plugin
			//the old redirect url will continue to work
			routes.MapRoute("Plugin.Payments.PayStation.PaymentCompleteLegacy",
				 "checkout/PaymentCompleted",
				 new { controller = "PaymentPayStation", action = "PaymentComplete" },
				 new[] { "Nop.Plugin.Payments.PayStation.Controllers" }
			);
		}

		public int Priority => 0;
	}
}
