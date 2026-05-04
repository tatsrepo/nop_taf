using Nop.Plugin.Misc.CorpQueryPlugin.Models;
using Nop.Plugin.Misc.CorpQueryPlugin.Services;
using Nop.Services.Configuration;
using Nop.Web.Framework.Controllers;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Web.Mvc;

namespace Nop.Plugin.Misc.CorpQueryPlugin.Controllers
{
    [AdminAuthorize]
    public class CorpQueryPluginController : Controller
    {
        ISettingService settingService;
        CorpQueryService corpQueryService;
        CorpQueryPluginSettings settings;

        public CorpQueryPluginController(ISettingService settingService, CorpQueryService corpQueryService, CorpQueryPluginSettings settings)
        {
            this.settingService = settingService;
            this.corpQueryService = corpQueryService;
            this.settings = settings;

            //WDV043
            ServicePointManager.ServerCertificateValidationCallback += delegate (object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
            {
                return true; // **** Always accept
            };
        }

        [AdminAuthorize]
        public ActionResult TestVoucher()
        {
            return View("~/Plugins/Misc.CorpQueryPlugin/Views/CorpQueryPlugin/TestVoucher.cshtml");
        }

        [HttpPost]
        [AdminAuthorize]
        public JsonResult TestVoucher(string voucherNumber, int voucherType)
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;  //WDV043
            var corpResult = corpQueryService.GetVoucherBalance(voucherNumber, voucherType);
            return Json(corpResult);
        }

        [AdminAuthorize]
        public ActionResult TestCustomer()
        {
            return View("~/Plugins/Misc.CorpQueryPlugin/Views/CorpQueryPlugin/TestCustomer.cshtml");
        }

        [HttpPost]
        [AdminAuthorize]
        public JsonResult TestCustomer(string altCode, int customerType)
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;  //WDV043
            var corpResult = corpQueryService.GetCustomerFromAltCode(altCode, customerType);
            return Json(corpResult);
        }

        [AdminAuthorize]
        [ChildActionOnly]
        public ActionResult Configure()
        {
            SettingsModel model = new SettingsModel
            {
                CorpAddress = settings.CorpAddress,
            };
            return View("~/Plugins/Misc.CorpQueryPlugin/Views/CorpQueryPlugin/Configure.cshtml", model);
        }

        [HttpPost]
        [AdminAuthorize]
        [ChildActionOnly]
        public ActionResult Configure(SettingsModel model, string save)
        {
            if (!ModelState.IsValid)
                return Configure();

            settings.CorpAddress = model.CorpAddress;
            settingService.SaveSetting(settings);
            return View("~/Plugins/Misc.CorpQueryPlugin/Views/CorpQueryPlugin/Configure.cshtml", model);
        }
    }
}
