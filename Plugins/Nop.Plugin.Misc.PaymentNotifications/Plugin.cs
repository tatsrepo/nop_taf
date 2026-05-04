using Nop.Core.Domain.Messages;
using Nop.Core.Plugins;
using Nop.Services.Common;
using Nop.Services.Configuration;
using Nop.Services.Messages;
using System;
using System.IO;
using System.Reflection;
using System.Web.Routing;

namespace Nop.Plugin.Misc.PaymentNotifications
{
	public class PaymentNotificationsPlugin : BasePlugin, IMiscPlugin
	{

		ISettingService settingService;
		PaymentNotificationsSettings settings;
		IMessageTemplateService messageTemplateService;

		public PaymentNotificationsPlugin(ISettingService settingService, PaymentNotificationsSettings settings, IMessageTemplateService messageTemplateService)
		{
			this.settingService = settingService;
			this.settings = settings;
			this.messageTemplateService = messageTemplateService;
		}

		string GetTemplate(string templateName)
		{
			var stream = Assembly.GetExecutingAssembly()
				.GetManifestResourceStream(String.Format("Nop.Plugin.Misc.PaymentNotifications.{0}Template.txt", templateName));

			return new StreamReader(stream).ReadToEnd();
		}

		public override void Install()
		{
			var customerNotificationTemplate = new MessageTemplate
			{
				EmailAccountId = 1,
				Name = "OrderPaid.CustomerNotification",
				Subject = "Order receipt from %Store.Name%.",
				IsActive = true,
				Body = GetTemplate("CustomerNotification"),
			};

			messageTemplateService.InsertMessageTemplate(customerNotificationTemplate);

			var storeOwnerNotificationTemplate = new MessageTemplate
			{
				EmailAccountId = 1,
				Name = "OrderPaid.StoreOwnerNotification",
				Subject = "%Store.Name%. Purchase Receipt for Order #%Order.OrderNumber%",
				IsActive = true,
				Body = GetTemplate("StoreOwnerNotification"),
			};

			messageTemplateService.InsertMessageTemplate(storeOwnerNotificationTemplate);

			settings = new PaymentNotificationsSettings()
			{
				StoreOwnerNotificationTemplateId = storeOwnerNotificationTemplate.Id,
				CustomerNotificationTemplateId = customerNotificationTemplate.Id,
				SendCustomerNotification = true,
				SendStoreOwnerNotification = true,
			};
			settingService.SaveSetting(settings);
			base.Install();
		}

		public override void Uninstall()
		{
			//note: there is no way to delete a template once installed
			base.Uninstall();
		}

		public void GetConfigurationRoute(out string actionName, out string controllerName, out RouteValueDictionary routeValues)
		{
			actionName = "Configure";
			controllerName = "PaymentNotifications";

			routeValues = new RouteValueDictionary()
			{
                { "Namespaces", "Nop.Plugin.Misc.PaymentNotifications.Controllers" }, 
                { "area", null }
            };
		}
	}
}
