using Nop.Core;
using Nop.Core.Domain.Discounts;
using Nop.Core.Domain.Orders;
using Nop.Core.Plugins;
using Nop.Services.Configuration;
using Nop.Services.Discounts;
using Nop.Services.Localization;
using System;
using System.Linq;

namespace Nop.Plugin.DiscountRules.BuyXGetY
{
	public partial class BuyXGetYDiscountRequirementRule : BasePlugin, IDiscountRequirementRule
	{
		private readonly ISettingService _settingService;

		public BuyXGetYDiscountRequirementRule(ISettingService settingService) => _settingService = settingService;

		/// <summary>
		/// Check discount requirement
		/// </summary>
		/// <param name="request">Object that contains all information required to check the requirement (Current customer, discount, etc)</param>
		/// <returns>true - requirement is met; otherwise, false</returns>
		public bool CheckRequirement(CheckDiscountRequirementRequest request)
		{

			if (request == null)
				throw new ArgumentNullException("request");

			if (request.DiscountRequirement == null)
				throw new NopException("Discount requirement is not set");

			if (request.Customer == null)
				return false;

			if (request.Customer.ShoppingCartItems.Count == 0)
				return false;

			var buyQty = _settingService.GetSettingByKey<int>(string.Format("DiscountRequirement.BuyXGetY.BuyQuantity-{0}", request.DiscountRequirement.Id));
			var freeQty = _settingService.GetSettingByKey<int>(string.Format("DiscountRequirement.BuyXGetY.GetQuantity-{0}", request.DiscountRequirement.Id));

			if (buyQty == 0 || freeQty == 0)
				return false;

			var catQuery = from sci in request.Customer.ShoppingCartItems
						   where sci.ShoppingCartType == ShoppingCartType.ShoppingCart
						   select new { sci.Product.ProductCategories, sci.ProductId, sci.Quantity, sci.Product.Price };

			var cats = catQuery.ToList();

			bool found = false;
			foreach (var cat in cats)
			{
				bool inCat = false;
				foreach (var pcat in cat.ProductCategories)
				{
					if (pcat.CategoryId == 10409 || pcat.CategoryId == 10410)
					{
						inCat = true;
						break;
					}
				}
				if (inCat)
				{
					request.DiscountRequirement.Discount.DiscountAmount = 100;
					found = true;
				}
			}
			return found;
		}

		/// <summary>
		/// Get URL for rule configuration
		/// </summary>
		/// <param name="discountId">Discount identifier</param>
		/// <param name="discountRequirementId">Discount requirement identifier (if editing)</param>
		/// <returns>URL</returns>
		public string GetConfigurationUrl(int discountId, int? discountRequirementId)
		{
			//configured in RouteProvider.cs
			string result = "Plugins/DiscountRulesBuyXGetY/Configure/?discountId=" + discountId;
			if (discountRequirementId.HasValue)
				result += string.Format("&discountRequirementId={0}", discountRequirementId.Value);

			return result;
		}

		public override void Install()
		{
			//locales
			this.AddOrUpdatePluginLocaleResource("Plugins.Discounts.BuyXGetY.Fields.BuyQuantity", "Required buy quantity");
			this.AddOrUpdatePluginLocaleResource("Plugins.Discounts.BuyXGetY.Fields.BuyQuantity.Hint", "Required buy quantity.");
			this.AddOrUpdatePluginLocaleResource("Plugins.Discounts.BuyXGetY.Fields.GetQuantity", "Get free quantity");
			this.AddOrUpdatePluginLocaleResource("Plugins.Discounts.BuyXGetY.Fields.GetQuantity.Hint", "Get FREE quantity.");
			this.AddOrUpdatePluginLocaleResource("Plugins.Discounts.BuyXGetY.Fields.CalculationMethod", "Calculation method");
			this.AddOrUpdatePluginLocaleResource("Plugins.Discounts.BuyXGetY.Fields.CalculationMethod.Hint", "Calculation method.");
			this.AddOrUpdatePluginLocaleResource("Plugins.Discounts.BuyXGetY.Fields.CalculationMethod.Totally", "Calculate for all selected products totally");
			this.AddOrUpdatePluginLocaleResource("Plugins.Discounts.BuyXGetY.Fields.CalculationMethod.Separately", "Calculate for each product separately");
			base.Install();
		}

		public override void Uninstall()
		{
			//locales
			this.DeletePluginLocaleResource("Plugins.Discounts.BuyXGetY.Fields.BuyQuantity");
			this.DeletePluginLocaleResource("Plugins.Discounts.BuyXGetY.Fields.BuyQuantity.Hint");
			this.DeletePluginLocaleResource("Plugins.Discounts.BuyXGetY.Fields.GetQuantity");
			this.DeletePluginLocaleResource("Plugins.Discounts.BuyXGetY.Fields.GetQuantity.Hint");
			this.DeletePluginLocaleResource("Plugins.Discounts.BuyXGetY.Fields.CalculationMethod");
			this.DeletePluginLocaleResource("Plugins.Discounts.BuyXGetY.Fields.CalculationMethod.Hint");
			this.DeletePluginLocaleResource("Plugins.Discounts.BuyXGetY.Fields.CalculationMethod.Totally");
			this.DeletePluginLocaleResource("Plugins.Discounts.BuyXGetY.Fields.CalculationMethod.Separately");
			base.Uninstall();
		}
	}
}