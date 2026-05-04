using System.Web.Mvc;
using System.Web.Routing;
using Nop.Web.Framework.Mvc.Routes;

namespace Nop.Plugin.Misc.PaymentNotifications
{

	public partial class RouteProvider : IRouteProvider
	{

		public void RegisterRoutes(RouteCollection routes)
		{

			routes.MapRoute("Plugin.Misc.PaymentNotifications.Configure",
				 "Plugins/PaymentNotifications/Configure",
				 new { controller = "PaymentNotifications", action = "Configure" },
				 new[] { "Nop.Plugin.Misc.PaymentNotifications.Controllers" }
			);

		}

		public int Priority
		{
			get { return 0; }
		}

	}

}
