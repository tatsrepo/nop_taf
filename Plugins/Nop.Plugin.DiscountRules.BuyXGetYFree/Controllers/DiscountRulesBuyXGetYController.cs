using Nop.Core.Domain.Discounts;
using Nop.Plugin.DiscountRules.BuyXGetY.Models;
using Nop.Services.Configuration;
using Nop.Services.Discounts;
using Nop.Services.Security;
using Nop.Web.Framework.Controllers;
using Nop.Web.Framework.Security;
using System;
using System.Linq;
using System.Web.Mvc;

namespace Nop.Plugin.DiscountRules.BuyXGetY.Controllers
{
	[AdminAuthorize]
	public class DiscountRulesBuyXGetYController : BasePluginController
	{
		private readonly IDiscountService _discountService;
		private readonly ISettingService _settingService;
		private readonly IPermissionService _permissionService;

		public DiscountRulesBuyXGetYController(IDiscountService discountService,
			ISettingService settingService,
			IPermissionService permissionService)
		{
			_discountService = discountService;
			_settingService = settingService;
			_permissionService = permissionService;
		}

		public ActionResult Configure(int discountId, int? discountRequirementId)
		{
			if (!_permissionService.Authorize(StandardPermissionProvider.ManageDiscounts))
				return Content("Access denied");

			var discount = _discountService.GetDiscountById(discountId);
			if (discount == null)
				throw new ArgumentException("Discount could not be loaded");

			if (discountRequirementId.HasValue)
			{
				var discountRequirement = discount.DiscountRequirements.FirstOrDefault(dr => dr.Id == discountRequirementId.Value);
				if (discountRequirement == null)
					return Content("Failed to load requirement.");
			}

			var requirementId = discountRequirementId.HasValue ? discountRequirementId.Value : 0;
			var model = new RequirementModel
			{
				RequirementId = requirementId,
				DiscountId = discountId,
				BuyQuantity = _settingService.GetSettingByKey<int>(string.Format("DiscountRequirement.BuyXGetY.BuyQuantity-{0}", requirementId)),
				GetQuantity = _settingService.GetSettingByKey<int>(string.Format("DiscountRequirement.BuyXGetY.GetQuantity-{0}", requirementId))
			};

			//add a prefix
			ViewData.TemplateInfo.HtmlFieldPrefix = string.Format("DiscountRulesBuyXGetY{0}", requirementId);

			return View("~/Plugins/DiscountRules.BuyXGetY/Views/DiscountRulesBuyXGetY/Configure.cshtml", model);
		}

		[HttpPost]
		[AdminAntiForgery]
		public ActionResult Configure(int discountId, int? discountRequirementId, int buyQuantity, int getQuantity)
		{
			if (!_permissionService.Authorize(StandardPermissionProvider.ManageDiscounts))
				return Content("Access denied");

			var discount = _discountService.GetDiscountById(discountId);
			if (discount == null)
				throw new ArgumentException("Discount could not be loaded");

			DiscountRequirement discountRequirement = null;
			if (discountRequirementId.HasValue)
				discountRequirement = discount.DiscountRequirements.FirstOrDefault(dr => dr.Id == discountRequirementId.Value);

			if (discountRequirement != null)
			{
				//update existing rule
				_settingService.SetSetting(string.Format("DiscountRequirement.BuyXGetY.BuyQuantity-{0}", discountRequirement.Id), buyQuantity);
				_settingService.SetSetting(string.Format("DiscountRequirement.BuyXGetY.GetQuantity-{0}", discountRequirement.Id), getQuantity);
			}
			else
			{
				//save new rule
				discountRequirement = new DiscountRequirement
				{
					DiscountRequirementRuleSystemName = "DiscountRequirement.BuyXGetY"
				};
				discount.DiscountRequirements.Add(discountRequirement);
				_discountService.UpdateDiscount(discount);

				_settingService.SetSetting(string.Format("DiscountRequirement.BuyXGetY.BuyQuantity-{0}", discountRequirement.Id), buyQuantity);
				_settingService.SetSetting(string.Format("DiscountRequirement.BuyXGetY.GetQuantity-{0}", discountRequirement.Id), getQuantity);
			}
			return Json(new { Result = true, NewRequirementId = discountRequirement.Id }, JsonRequestBehavior.AllowGet);
		}
	}
}