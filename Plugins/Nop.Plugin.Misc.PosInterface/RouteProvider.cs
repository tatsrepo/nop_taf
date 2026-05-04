using Nop.Web.Framework.Mvc.Routes;
using System.Web.Mvc;
using System.Web.Routing;

namespace Nop.Plugin.Misc.PosInterface
{
	public partial class RouteProvider : IRouteProvider
	{
		public void RegisterRoutes(RouteCollection routes)
		{
			routes.MapRoute("Plugin.Misc.PosInterface.Configure",
				 "Plugins/PosInterface/Configure",
				 new { controller = "PosInterface", action = "Configure" },
				 new[] { "Nop.Plugin.Misc.PosInterface.Controllers" }
			);
		}

		public int Priority
		{
			get { return 0; }
		}
	}
}