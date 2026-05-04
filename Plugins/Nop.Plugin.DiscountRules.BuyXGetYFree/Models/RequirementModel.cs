using Nop.Web.Framework;

namespace Nop.Plugin.DiscountRules.BuyXGetY.Models
{
	public class RequirementModel
	{
		public int DiscountId { get; set; }

		public int RequirementId { get; set; }

		[NopResourceDisplayName("Plugins.Discounts.BuyXGetY.Fields.BuyQuantity")]
		public int BuyQuantity { get; set; }

		[NopResourceDisplayName("Plugins.Discounts.BuyXGetY.Fields.GetQuantity")]
		public int GetQuantity { get; set; }
	}
}