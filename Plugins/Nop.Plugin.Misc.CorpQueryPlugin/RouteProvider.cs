using System.Web.Mvc;
using System.Web.Routing;
using Nop.Web.Framework.Mvc.Routes;

namespace Nop.Plugin.Misc.CorpQueryPlugin
{
	public partial class RouteProvider : IRouteProvider
	{
		public void RegisterRoutes(RouteCollection routes)
		{
			routes.MapRoute("Plugin.Misc.CorpQueryPlugin.Configure",
				 "Plugins/CorpQueryPlugin/Configure",
				 new { controller = "CorpQueryPlugin", action = "Configure" },
				 new[] { "Nop.Plugin.Misc.CorpQueryPlugin.Controllers" }
			);

			routes.MapRoute("Plugin.Misc.CorpQueryPlugin.TestVoucher",
				 "Plugins/CorpQueryPlugin/TestVoucher",
				 new { controller = "CorpQueryPlugin", action = "TestVoucher" },
				 new[] { "Nop.Plugin.Misc.CorpQueryPlugin.Controllers" }
			);

			routes.MapRoute("Plugin.Misc.CorpQueryPlugin.TestCustomer",
				 "Plugins/CorpQueryPlugin/TestCustomer",
				 new { controller = "CorpQueryPlugin", action = "TestCustomer" },
				 new[] { "Nop.Plugin.Misc.CorpQueryPlugin.Controllers" }
			);
		}

		public int Priority
		{
			get { return 0; }
		}
	}
}
