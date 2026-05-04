using Nop.Services.Configuration;
using Nop.Web.Framework.Controllers;
using Nop.Plugin.Misc.RestService.Models;
using System.Web.Mvc;

namespace Nop.Plugin.Misc.RestService.Controllers
{
	[AdminAuthorize]
	public class AdminController : BasePluginController
	{
		private readonly ISettingService _settingService;
		private readonly RestServiceSettings _settings;

		public AdminController(ISettingService settingService, RestServiceSettings settings)
		{
			_settingService = settingService;
			_settings = settings;
		}

		[AdminAuthorize]
		[ChildActionOnly]
		public ActionResult Configure()
		{
			var model = new ConfigureModel()
			{
				APIKey = _settings.APIKey
			};
			return View("~/Plugins/Misc.RestService/Views/Configure.cshtml", model);
		}

		[HttpPost]
		[AdminAuthorize]
		[ValidateAntiForgeryToken]
		[ChildActionOnly]
		public ActionResult Configure(ConfigureModel model)
		{
			_settings.APIKey = model.APIKey;

			_settingService.SaveSetting(_settings);
			SuccessNotification("Settings saved..");

			return View("~/Plugins/Misc.RestService/Views/Configure.cshtml", model);
		}
	}
}