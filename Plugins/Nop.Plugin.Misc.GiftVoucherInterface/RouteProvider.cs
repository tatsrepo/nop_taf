using System.Web.Mvc;
using System.Web.Routing;
using Nop.Web.Framework.Mvc.Routes;

namespace Nop.Plugin.Misc.GiftVoucherInterface
{
	public partial class RouteProvider : IRouteProvider
	{
		public void RegisterRoutes(RouteCollection routes)
		{
			routes.MapRoute("Plugin.Misc.GiftVoucherInterface.Configure",
				 "Plugins/GiftVoucherInterface/Configure",
				 new { controller = "GiftVoucherInterface", action = "Configure" },
				 new[] { "Nop.Plugin.Misc.GiftVoucherInterface.Controllers" }
			);
		}

		public int Priority
		{
			get { return 0; }
		}
	}
}
