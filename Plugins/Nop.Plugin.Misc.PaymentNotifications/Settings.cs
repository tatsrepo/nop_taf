using Nop.Core.Configuration;

namespace Nop.Plugin.Misc.PaymentNotifications
{

    public class PaymentNotificationsSettings : ISettings
    {
        public int CustomerNotificationTemplateId { get; set; }
        public int StoreOwnerNotificationTemplateId { get; set; }
        public bool SendCustomerNotification { get; set; }
        public bool SendStoreOwnerNotification { get; set; }
    }

}