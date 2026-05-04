using System.ComponentModel;

namespace Nop.Plugin.Misc.GiftVoucherInterface.Models
{
	public class SettingsModel
	{
		[DisplayName("Voucher type")]
		public int VoucherType { get; set; }

		[DisplayName("Corp result valid for (minutes)")]
		public int ResultValidFor { get; set; }
	}
}
