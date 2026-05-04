using System;
using System.Web.Routing;
using Nop.Core.Domain.Catalog;
using Nop.Core.Domain.Orders;
using Nop.Core.Domain.Tasks;
using Nop.Core.Domain.Tax;
using Nop.Core.Plugins;
using Nop.Plugin.Misc.PosInterface.Data;
using Nop.Services.Catalog;
using Nop.Services.Common;
using Nop.Services.Configuration;
using Nop.Services.Orders;
using Nop.Services.Tasks;
using Nop.Services.Tax;

namespace Nop.Plugin.Misc.PosInterface
{
	public class PosInterfacePlugin : BasePlugin, IMiscPlugin
	{
		PosInterfaceObjectContext context;
		ISettingService settingService;
		IProductAttributeService productAttributeService;
		PosInterfaceSettings settings;
		IScheduleTaskService scheduleTaskService;
		ICategoryService categoryService;

		public PosInterfacePlugin(PosInterfaceObjectContext context,
			ISettingService settingService,
			IProductAttributeService productAttributeService,
			PosInterfaceSettings settings,
			IScheduleTaskService scheduleTaskService,
			ICategoryService categoryService)
		{
			this.context = context;
			this.settingService = settingService;
			this.productAttributeService = productAttributeService;
			this.settings = settings;
			this.scheduleTaskService = scheduleTaskService;
			this.categoryService = categoryService;
		}

		public override void Install()
		{
			settings = new PosInterfaceSettings()
			{
				Username = "gladiator",
				Password = "istherenooneelse",
				PurgeAfter = 35,
			};

			context.Install();
			settings.TaskId = CreateScheduleTask();

			//settings.SizeAttributeId = CreateSizeAttribute();
			//settings.NewCategoryId = CreateNewCategory();

            settingService.SaveSetting(settings);
			base.Install();
		}

		int CreateScheduleTask()
		{
			ScheduleTask scheduleTask = scheduleTaskService.GetTaskByType("Nop.Plugin.Misc.PosInterface.BackgroundTask, Nop.Plugin.Misc.PosInterface");
			if (scheduleTask == null)
			{
				scheduleTask = new ScheduleTask
				{
					Name = "PosInterface Background Task",
					Type = "Nop.Plugin.Misc.PosInterface.BackgroundTask, Nop.Plugin.Misc.PosInterface",
					Enabled = true,
					Seconds = (60 * 60) * 3, //3 hour
				};
				scheduleTaskService.InsertTask(scheduleTask);
			}
			return scheduleTask.Id;
        }

		int CreateSizeAttribute()
		{
			ProductAttribute sizeAttribute = productAttributeService.GetProductAttributeById(settings.SizeAttributeId);
			if (sizeAttribute == null)
			{ 
				sizeAttribute = new ProductAttribute { Name = "Size" };
				productAttributeService.InsertProductAttribute(sizeAttribute);
			}
			return sizeAttribute.Id;
		}

		int CreateNewCategory()
		{
			Category newCategory = categoryService.GetCategoryById(settings.NewCategoryId);
			if (newCategory == null)
			{ 
				newCategory = new Category
				{
					CreatedOnUtc = DateTime.UtcNow,
					UpdatedOnUtc = DateTime.UtcNow,
					Name = "New from POS",
					DisplayOrder = -999,
				};
				categoryService.InsertCategory(newCategory);
			}
			return newCategory.Id;
		}

		public override void Uninstall()
		{
			//Uninstalling will break this Application --> Make sure you know what you're doing

			var scheduledTask = scheduleTaskService.GetTaskByType("Nop.Plugin.Misc.PosInterface.BackgroundTask, Nop.Plugin.Misc.PosInterface");

			if (scheduledTask != null)
				scheduleTaskService.DeleteTask(scheduledTask);

			var settings = settingService.LoadSetting<PosInterfaceSettings>(storeId: 0);

			settingService.DeleteSetting(settings, x => x.Username, 0);
			settingService.DeleteSetting(settings, x => x.Password, 0);
			settingService.DeleteSetting(settings, x => x.PurgeAfter, 0);
			settingService.DeleteSetting(settings, x => x.SizeUpd, 0);
			settingService.DeleteSetting(settings, x => x.TaskId, 0);
			settingService.DeleteSetting(settings, x => x.MensCategoryId, 0);
			settingService.DeleteSetting(settings, x => x.MensRecentlyAddedCategoryId, 0);
			settingService.DeleteSetting(settings, x => x.MensOnSaleCategoryId, 0);
			settingService.DeleteSetting(settings, x => x.WomensCategoryId, 0);
			settingService.DeleteSetting(settings, x => x.WomensRecentlyAddedCategoryId, 0);
			settingService.DeleteSetting(settings, x => x.WomensOnSaleCategoryId, 0);

			context.Uninstall();
			base.Uninstall();
		}

		public void GetConfigurationRoute(out string actionName, out string controllerName, out RouteValueDictionary routeValues)
		{
			actionName = "Configure";
			controllerName = "PosInterface";

			routeValues = new RouteValueDictionary()
			{
				{ "Namespaces", "Nop.Plugin.Misc.PosInterface.Controllers" }, 
				{ "area", null }
			};
		}
	}
}
