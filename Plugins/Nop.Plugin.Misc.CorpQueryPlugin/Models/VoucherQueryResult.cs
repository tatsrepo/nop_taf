using System;

namespace Nop.Plugin.Misc.CorpQueryPlugin.Models
{
	public class VoucherQueryResult
	{
		public string VoucherNumber { get; set; }
		public decimal OriginalAmount { get; set; }
		public decimal RedeemedAmount { get; set; }
		public decimal RemainingAmount { get; set; }
		public int VoucherType { get; set; }
		public DateTime ExpiryDate { get; set; }
	}
}
