using Nop.Web.Framework.Mvc.Routes;
using System.Web.Mvc;
using System.Web.Routing;

namespace Nop.Plugin.DiscountRules.BuyXGetY
{
	public partial class RouteProvider : IRouteProvider
	{
		public void RegisterRoutes(RouteCollection routes)
		{
			routes.MapRoute("Plugin.DiscountRules.BuyXGetY.Configure",
				 "Plugins/DiscountRulesBuyXGetY/Configure",
				 new { controller = "DiscountRulesBuyXGetY", action = "Configure" },
				 new[] { "Nop.Plugin.DiscountRules.BuyXGetY.Controllers" }
			);
		}
		public int Priority => 0;
	}
}
