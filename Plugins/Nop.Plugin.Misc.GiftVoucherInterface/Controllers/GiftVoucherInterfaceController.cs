using System.Web.Mvc;
using Nop.Plugin.Misc.GiftVoucherInterface.Models;
using Nop.Services.Configuration;
using Nop.Web.Framework.Controllers;

namespace Nop.Plugin.Misc.GiftVoucherInterface.Controllers
{
	[AdminAuthorize]
	public class GiftVoucherInterfaceController : Controller
	{
		ISettingService settingService;
		GiftVoucherInterfaceSettings settings;

		public GiftVoucherInterfaceController(ISettingService settingService, GiftVoucherInterfaceSettings settings)
		{
			this.settingService = settingService;
			this.settings = settings;
		}

		[AdminAuthorize]
		[ChildActionOnly]
		public ActionResult Configure()
		{
			SettingsModel model = new SettingsModel
			{
				VoucherType = settings.VoucherType,
				ResultValidFor = settings.ResultValidFor,
			};
			return View("~/Plugins/Misc.GiftVoucherInterface/Views/GiftVoucherInterface/Configure.cshtml", model);
		}

		[HttpPost]
		[AdminAuthorize]
		[ChildActionOnly]
		public ActionResult Configure(SettingsModel model, string save)
		{
			if (!ModelState.IsValid)
				return Configure();

			settings.VoucherType = model.VoucherType;
			settings.ResultValidFor = model.ResultValidFor;

			settingService.SaveSetting(settings);
			return View("~/Plugins/Misc.GiftVoucherInterface/Views/GiftVoucherInterface/Configure.cshtml", model);
		}
	}
}
