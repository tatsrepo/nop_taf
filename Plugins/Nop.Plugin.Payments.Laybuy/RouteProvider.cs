using System.Web.Mvc;
using System.Web.Routing;
using Nop.Web.Framework.Mvc.Routes;
using Nop.Web.Framework.Localization;
using System.Linq;

namespace Nop.Plugin.Payments.Laybuy
{
	public partial class RouteProvider : IRouteProvider
	{
		public void RegisterRoutes(RouteCollection routes)
		{
			routes.MapRoute("Plugin.Payments.Laybuy.Configure",
				 "Plugins/PaymentLaybuy/Configure",
				 new { controller = "PaymentLaybuy", action = "Configure" },
				 new[] { "Nop.Plugin.Payments.Laybuy.Controllers" }
			);

			routes.MapRoute("Plugin.Payments.Laybuy.PaymentInfo",
				 "Plugins/PaymentLaybuy/PaymentInfo",
				 new { controller = "PaymentLaybuy", action = "PaymentInfo" },
				 new[] { "Nop.Plugin.Payments.Laybuy.Controllers" }
			);

			routes.MapRoute("Plugin.Payments.Laybuy.PaymentComplete",
				 "Plugins/PaymentLaybuy/PaymentComplete",
				 new { controller = "PaymentLaybuy", action = "PaymentComplete" },
				 new[] { "Nop.Plugin.Payments.Laybuy.Controllers" }
			);

			routes.MapLocalizedRoute("CheckoutCancelled",
				"checkout/cancelled/{orderId}",
				new { controller = "Checkout", action = "Cancelled", orderId = UrlParameter.Optional },
				new { orderId = @"\d+" },
				new[] { "Nop.Web.Controllers"}
			);

			routes.MapLocalizedRoute("CheckoutFailure",
				"checkout/failure/{orderId}",
				new { controller = "Checkout", action = "Failure", orderId = UrlParameter.Optional },
				new { orderId = @"\d+" },
				new[] { "Nop.Web.Controllers" }
			);
		}

		public int Priority
		{
			get { return 0; }
		}
	}
}
