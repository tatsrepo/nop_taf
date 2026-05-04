using Nop.Plugin.Shipping.Custom.Models;
using Nop.Services.Configuration;
using Nop.Services.Logging;
using Nop.Web.Framework.Controllers;
using System.Web.Mvc;
using Nop.Core.Infrastructure;

namespace Nop.Plugin.Shipping.Custom.Controllers
{
	public class ShippingCustomController : Controller
	{
		ISettingService settingService;
		CustomShippingSettings settings;

		public ShippingCustomController()
		{
			settingService = EngineContext.Current.Resolve<ISettingService>();
			settings = EngineContext.Current.Resolve<CustomShippingSettings>();
		}

		[AdminAuthorize]
		[ChildActionOnly]
		public ActionResult Configure()
		{
			var model = new SettingsModel
			{
				Name = settings.Name,
				Description = settings.Description,
				EligibleCities = settings.EligibleCities
			};
			return View("~/Plugins/Shipping.Custom/Views/ShippingCustom/Configure.cshtml", model);
		}

		[HttpPost]
		[AdminAuthorize]
		[ChildActionOnly]
		public ActionResult Configure(SettingsModel model)
		{
			if (!ModelState.IsValid)
				return Configure();

			settings.Name = model.Name;
			settings.Description = model.Description;
			settings.EligibleCities = model.EligibleCities;
            settingService.SaveSetting(settings);
			return View("~/Plugins/Shipping.Custom/Views/ShippingCustom/Configure.cshtml", model);
		}
	}
}