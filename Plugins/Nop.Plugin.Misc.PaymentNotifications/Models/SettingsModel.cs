using System.ComponentModel;

namespace Nop.Plugin.Misc.PaymentNotifications.Models
{
    public class SettingsModel
    {
        [DisplayName("Send customer notification")]
        public bool SendCustomerNotification { get; set; }

        [DisplayName("Send store owner notification")]
        public bool SendStoreOwnerNotification { get; set; }

    }
}
