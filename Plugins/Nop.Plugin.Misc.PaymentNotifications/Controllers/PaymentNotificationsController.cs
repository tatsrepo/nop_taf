using Nop.Plugin.Misc.PaymentNotifications.Models;
using Nop.Plugin.Misc.PaymentNotifications.Services;
using Nop.Services.Configuration;
using Nop.Web.Framework.Controllers;
using System.Web.Mvc;

namespace Nop.Plugin.Misc.PaymentNotifications.Controllers
{
    [AdminAuthorize]
    public class PaymentNotificationsController : Controller
    {
        ISettingService settingService;
        PaymentNotificationsSettings settings;

        public PaymentNotificationsController(ISettingService settingService, PaymentNotificationsSettings settings)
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
                SendCustomerNotification = settings.SendCustomerNotification,
                SendStoreOwnerNotification = settings.SendStoreOwnerNotification,
            };
			return View("~/Plugins/Misc.PaymentNotifications/Views/PaymentNotifications/Configure.cshtml", model);
        }

        [HttpPost]
        [AdminAuthorize]
        [ChildActionOnly]
        public ActionResult Configure(SettingsModel model, string save)
        {
            if (!ModelState.IsValid)
                return Configure();

            settings.SendCustomerNotification = model.SendCustomerNotification;
            settings.SendStoreOwnerNotification = model.SendStoreOwnerNotification;
            settingService.SaveSetting(settings);
			return View("~/Plugins/Misc.PaymentNotifications/Views/PaymentNotifications/Configure.cshtml", model);
        }
    }
}
