using Nop.Web.Framework.Mvc;

namespace Nop.Plugin.Shipping.Custom.Models
{
	public class SettingsModel : BaseNopModel
	{
		public string Name { get; set; }

		public string Description { get; set; }

		public string EligibleCities { get; set; }
	}
}