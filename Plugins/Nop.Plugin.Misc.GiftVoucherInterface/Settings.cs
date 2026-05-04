using Nop.Core.Configuration;

namespace Nop.Plugin.Misc.GiftVoucherInterface
{
	public class GiftVoucherInterfaceSettings : ISettings
	{
		public int VoucherType { get; set; }
		public int ResultValidFor { get; set; }
		public int TaskId { get; set; }
	}
}