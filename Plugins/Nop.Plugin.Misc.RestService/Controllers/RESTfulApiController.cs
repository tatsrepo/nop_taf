using Nop.Web.Framework.Controllers;
using System;
using System.Web.Mvc;
namespace Nop.Plugin.Misc.RestService.Controllers
{
	public class RESTfulApiController : BaseController
	{
		#region Fields
		RestServiceSettings settings;
		#endregion

		#region Ctor
		public RESTfulApiController(RestServiceSettings settings)
		{
			this.settings = settings;
		}
		#endregion

		public ActionResult MedicalReferralTYEMail(string data, string apiToken)
		{
			if (!IsApiTokenValid(apiToken))
				return InvalidApiToken(apiToken);

			return Successful("data accepted");
		}

		#region Misc
		public ActionResult InvalidApiToken(string apiKey)
		{
			return ErrorOccured(string.IsNullOrWhiteSpace(apiKey) ? "No API Key supplied." : "Invalid API Key!!!");
		}

		public ActionResult ErrorOccured(string errorMessage)
		{
			return Json(new
			{
				success = false,
				errorMessage = errorMessage
			}, JsonRequestBehavior.AllowGet);
		}

		public ActionResult Successful(object data)
		{
			return Json(new
			{
				success = true,
				data = data
			}, JsonRequestBehavior.AllowGet);
		}

		private bool IsApiTokenValid(string apiKey)
		{
			if (string.IsNullOrWhiteSpace(apiKey) || string.IsNullOrWhiteSpace(settings.APIKey))
			{
				return false;
			}

			return settings.APIKey.Trim().Equals(apiKey.Trim(), StringComparison.InvariantCultureIgnoreCase);
		}
		#endregion
	}
}
/*
$.post('http://localhost:8024/RESTfulApi/SendToCorp?data=wilfredo@today.co.nz&apiToken=7a1c1b3f-b429-588b-a87f-43bc6bda7823', null,
	function (response)
	{
		console.log(response);
	});
*/