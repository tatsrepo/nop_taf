using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Mvc;
using Newtonsoft.Json.Linq;
using Nop.Core.Infrastructure;

namespace Nop.Web.Framework.Security.Captcha
{
	//WDV035 Old (v1)
	//public class CaptchaValidatorAttribute : ActionFilterAttribute
	//{
	//    private const string CHALLENGE_FIELD_KEY = "recaptcha_challenge_field";
	//    private const string RESPONSE_FIELD_KEY = "recaptcha_response_field";

	//    public override void OnActionExecuting(ActionExecutingContext filterContext)
	//    {
	//        bool valid = false;
	//        var captchaChallengeValue = filterContext.HttpContext.Request.Form[CHALLENGE_FIELD_KEY];
	//        var captchaResponseValue = filterContext.HttpContext.Request.Form[RESPONSE_FIELD_KEY];
	//        if (!string.IsNullOrEmpty(captchaChallengeValue) && !string.IsNullOrEmpty(captchaResponseValue))
	//        {
	//            var captchaSettings = EngineContext.Current.Resolve<CaptchaSettings>();
	//            if (captchaSettings.Enabled)
	//            {
	//                //validate captcha
	//                var captchaValidtor = new Recaptcha.RecaptchaValidator
	//                {
	//                    PrivateKey = captchaSettings.ReCaptchaPrivateKey,
	//                    RemoteIP = filterContext.HttpContext.Request.UserHostAddress,
	//                    Challenge = captchaChallengeValue,
	//                    Response = captchaResponseValue
	//                };

	//                var recaptchaResponse = captchaValidtor.Validate();
	//                valid = recaptchaResponse.IsValid;
	//            }
	//        }

	//        //this will push the result value into a parameter in our Action  
	//        filterContext.ActionParameters["captchaValid"] = valid;

	//        base.OnActionExecuting(filterContext);
	//    }
	//}

	//WDV035 New (v2)
	public class CaptchaValidatorAttribute : ActionFilterAttribute
	{
		private const string RESPONSE_FIELD_KEY = "g-reCAPTCHA-response";

		public override void OnActionExecuting(ActionExecutingContext filterContext)
		{
			var valid = false;
			var captchaResponseValue = filterContext.HttpContext.Request.Form[RESPONSE_FIELD_KEY];
			if (!string.IsNullOrEmpty(captchaResponseValue))
			{
				var captchaSettings = EngineContext.Current.Resolve<CaptchaSettings>();
				if (captchaSettings.Enabled)
					valid = Task.Factory.StartNew(async () => await ValidateResponse(captchaResponseValue, captchaSettings.ReCaptchaPrivateKey).ConfigureAwait(false)).Unwrap().Result;
			}

			//this will push the result value into a parameter in our Action  
			filterContext.ActionParameters["captchaValid"] = valid;

			base.OnActionExecuting(filterContext);
		}

		private async Task<bool> ValidateResponse(string captchaResponseValue, string key)
		{
			var valid = false;
			var uribuilder = new UriBuilder("https://www.google.com/recaptcha/api/siteverify")
			{
				Query = string.Format("secret={0}&response={1}", key, captchaResponseValue)
			};
			using (var httpClient = new HttpClient())
			{
				var async = await httpClient.GetAsync(uribuilder.Uri);
				async.EnsureSuccessStatusCode();
				var readstring = await async.Content.ReadAsStringAsync();
				var resultobject = JObject.Parse(readstring);
				valid = resultobject.Value<bool>("success");
			}
			return valid;
		}
	}

}
