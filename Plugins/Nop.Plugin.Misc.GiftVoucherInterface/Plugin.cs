using System.Linq;
using System.Web.Routing;
using Nop.Core.Plugins;
using Nop.Services.Catalog;
using Nop.Services.Common;
using Nop.Services.Configuration;
using Nop.Services.Customers;
using Nop.Services.Orders;
using Nop.Services.Security;
using Nop.Services.Tasks;

namespace Nop.Plugin.Misc.GiftVoucherInterface
{
	public class GiftVoucherInterfacePlugin : BasePlugin, IMiscPlugin
	{
		ISettingService settingService;
		IProductAttributeService productAttributeService;
		ICheckoutAttributeService checkoutAttributeService;
		IPermissionService permissionService;
		ICustomerService customerService;
		GiftVoucherInterfaceSettings settings;
		IScheduleTaskService scheduleTaskService;

		public GiftVoucherInterfacePlugin(ISettingService settingService,
			IProductAttributeService productAttributeService,
			ICheckoutAttributeService checkoutAttributeService,
			IPermissionService permissionService,
			ICustomerService customerService,
			GiftVoucherInterfaceSettings settings,
			IScheduleTaskService scheduleTaskService)
		{
			this.settingService = settingService;
			this.productAttributeService = productAttributeService;
			this.checkoutAttributeService = checkoutAttributeService;
			this.permissionService = permissionService;
			this.customerService = customerService;
			this.settings = settings;
			this.scheduleTaskService = scheduleTaskService;
		}

		public override void Install()
		{

			var scheduledTask = new Core.Domain.Tasks.ScheduleTask
			{
				Name = "GiftVoucherInterface Background Task",
				Type = "Nop.Plugin.Misc.GiftVoucherInterface.BackgroundTask, Nop.Plugin.Misc.GiftVoucherInterface",
				Enabled = true,
				Seconds = 300, //5 minutes
			};

			scheduleTaskService.InsertTask(scheduledTask);

			settings = new GiftVoucherInterfaceSettings()
			{
				VoucherType = -1,
				ResultValidFor = 60, //1 hour
				TaskId = scheduledTask.Id,
			};

			settingService.SaveSetting(settings);

			//remove ability for administrators (and all other roles too) to manage gift cards through admin interface
			var giftCardPermissionRecord = permissionService.GetPermissionRecordBySystemName("ManageGiftCards");

			foreach (var role in customerService.GetAllCustomerRoles()
				.Where(r => r.PermissionRecords.Contains(giftCardPermissionRecord)))
			{
				role.PermissionRecords.Remove(giftCardPermissionRecord);
				customerService.UpdateCustomerRole(role);
			}
			base.Install();
		}

		public override void Uninstall()
		{

			var scheduledTask = scheduleTaskService.GetTaskById(settings.TaskId);

			if (scheduledTask != null)
				scheduleTaskService.DeleteTask(scheduledTask);

			base.Uninstall();
		}

		public void GetConfigurationRoute(out string actionName, out string controllerName, out RouteValueDictionary routeValues)
		{
			actionName = "Configure";
			controllerName = "GiftVoucherInterface";

			routeValues = new RouteValueDictionary()
			{
                { "Namespaces", "Nop.Plugin.Misc.GiftVoucherInterface.Controllers" }, 
                { "area", null }
            };
		}
	}
}
