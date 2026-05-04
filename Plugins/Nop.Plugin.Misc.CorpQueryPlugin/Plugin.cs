using Nop.Core.Plugins;
using Nop.Services.Common;
using Nop.Services.Configuration;
using System.Web.Routing;

namespace Nop.Plugin.Misc.CorpQueryPlugin
{
	public class CorpQueryPluginPlugin : BasePlugin, IMiscPlugin
	{
		ISettingService settingService;
		CorpQueryPluginSettings settings;

		public CorpQueryPluginPlugin(ISettingService settingService, CorpQueryPluginSettings settings)
		{
			this.settingService = settingService;
			this.settings = settings;
		}

		public override void Install()
		{
			settings = new CorpQueryPluginSettings()
			{
				CorpAddress = "https://servercorp:13601",
			};
			settingService.SaveSetting(settings);
			base.Install();
		}

		public override void Uninstall()
		{
			base.Uninstall();
		}

		public void GetConfigurationRoute(out string actionName, out string controllerName, out RouteValueDictionary routeValues)
		{
			actionName = "Configure";
			controllerName = "CorpQueryPlugin";

			routeValues = new RouteValueDictionary()
			{
                { "Namespaces", "Nop.Plugin.Misc.CorpQueryPlugin.Controllers" }, 
                { "area", null }
            };
		}
	}
}
