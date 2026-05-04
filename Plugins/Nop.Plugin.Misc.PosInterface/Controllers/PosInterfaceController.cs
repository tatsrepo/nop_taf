using Nop.Plugin.Misc.PosInterface.Models;
using Nop.Plugin.Misc.PosInterface.Services;
using Nop.Services.Catalog;
using Nop.Services.Configuration;
using Nop.Web.Framework.Controllers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace Nop.Plugin.Misc.PosInterface.Controllers
{
	[AdminAuthorize]
	public class PosInterfaceController : Controller
	{
		ISettingService settingService;
		PosInterfaceSettings settings;
		PosMappingService posMappingService;
		PosSizeRangeService posSizeRangeService;
		ICategoryService categoryService;
		ISpecificationAttributeService specificationAttributeService;

		public PosInterfaceController(
			ISettingService settingService, 
			PosInterfaceSettings settings,
			PosMappingService posMappingService,
			PosSizeRangeService posSizeRangeService,
			ICategoryService categoryService, 
			ISpecificationAttributeService specificationAttributeService)
		{
			this.settingService = settingService;
			this.settings = settings;
			this.posMappingService = posMappingService;
			this.posSizeRangeService = posSizeRangeService;
			this.categoryService = categoryService;
			this.specificationAttributeService = specificationAttributeService;
		}

		[AdminAuthorize]
		[ChildActionOnly]
		public ActionResult Configure()
		{
			SettingsModel model = new SettingsModel
			{
				Username = settings.Username,
				Password = settings.Password,
                SizeAttributeId = settings.SizeAttributeId,
				TaskIdId = settings.TaskId,
				NewCategoryId = settings.NewCategoryId,
                PurgeAfter = settings.PurgeAfter,
                SizeUpd = settings.SizeUpd,
                MensCategoryId = settings.MensCategoryId,
                MensRecentlyAddedCategoryId = settings.MensRecentlyAddedCategoryId,
                MensOnSaleCategoryId = settings.MensOnSaleCategoryId,
                WomensCategoryId = settings.WomensCategoryId,
                WomensRecentlyAddedCategoryId = settings.WomensRecentlyAddedCategoryId,
                WomensOnSaleCategoryId = settings.WomensOnSaleCategoryId

			};
			model.Items = posMapper();
			model.SizeRange = posSizeRanger();
			return View("~/Plugins/Misc.PosInterface/Views/PosInterface/Configure.cshtml", model);
		}

		[HttpPost]
		[AdminAuthorize]
		[ChildActionOnly]
		public ActionResult Configure(SettingsModel model, string save)
		{
			if (!ModelState.IsValid)
				return Configure();

			settings.Username = model.Username;
			settings.Password = model.Password;
			settings.SizeAttributeId = model.SizeAttributeId;
			settings.TaskId = model.TaskIdId;
			settings.NewCategoryId = model.NewCategoryId;
			settings.PurgeAfter = model.PurgeAfter;
			settings.SizeUpd = model.SizeUpd;
			settings.MensCategoryId = model.MensCategoryId;
			settings.MensRecentlyAddedCategoryId = model.MensRecentlyAddedCategoryId;
			settings.MensOnSaleCategoryId = model.MensRecentlyAddedCategoryId;
			settings.WomensCategoryId = model.WomensCategoryId;
			settings.WomensRecentlyAddedCategoryId = model.WomensRecentlyAddedCategoryId;
			settings.WomensOnSaleCategoryId = model.WomensOnSaleCategoryId;

			settingService.SaveSetting(settings);

			model.Items = posMapper();
			model.SizeRange = posSizeRanger();//WDV014

			return View("~/Plugins/Misc.PosInterface/Views/PosInterface/Configure.cshtml", model);
		}

		private List<PosMappingModel> posMapper()
		{
			return posMappingService.GetAllMappings().Select(m =>
			{
				var mapped = new PosMappingModel
				{
					FromType = m.FromType,
					FromKey = m.FromKey,
					ToType = m.ToType,
					AllowFiltering = m.AllowFiltering,
					IncludeInSeName = m.IncludeInSeName,
				};

				if (m.ToType == "Category")
				{
					var category = categoryService.GetCategoryById(m.ToId);

					mapped.ToItem = category.Name;
				}
				else if (m.ToType == "AttributeOption")
				{
					var attrOption = specificationAttributeService.GetSpecificationAttributeOptionById(m.ToId);

					mapped.ToItem = String.Format("{0}: {1}", attrOption.SpecificationAttribute.Name, attrOption.Name);
				}
				return mapped;
			}).ToList();
		}

		private List<PosSizeRangeModel> posSizeRanger()
		{
			return posSizeRangeService.GetAllMappings().Select(m =>
			{
				var mapped = new PosSizeRangeModel
				{
					Dept = m.Dept,
					Size = m.Size,
				};
			return mapped;
			}).ToList();
		}
	}
}
