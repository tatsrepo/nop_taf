using Nop.Web.Framework.Mvc;
using System.ComponentModel;

namespace Nop.Plugin.Misc.RestService.Models
{
	public class ConfigureModel : BaseNopModel
	{
		[DisplayName("API Key")]
		public string APIKey { get; set; }

		[DisplayName("Token Expires In(ms)")]
		public string TokenExpiresIn { get; set; }

		[DisplayName("Attribute Id for Mobile")]
		public int CAforMobileNumber { get; set; }
		
	}
}
