using Nop.Core.Configuration;

namespace Nop.Plugin.Shipping.Custom
{
	public class CustomShippingSettings : ISettings
	{
		public string Name { get; set; }
		public string Description { get; set; }
		public string EligibleCities { get; set; }
	}
}
