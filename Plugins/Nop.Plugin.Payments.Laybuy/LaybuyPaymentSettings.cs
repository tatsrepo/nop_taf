using Nop.Core.Configuration;

namespace Nop.Plugin.Payments.Laybuy
{
	public class LaybuyPaymentSettings : ISettings
	{
		public string CurrencyCode { get; set; }
		public string MerchantCode { get; set; }
		public string APIKey { get; set; }
		public string OrderEndPoint { get; set; }
		public string ReturnUrl { get; set; }
		public string ConfirmEndPoint { get; set; }
		public int TaskId { get; set; }
		public int PurgeAfter { get; set; }
		public int MediaId { get; set; }
	}
}
