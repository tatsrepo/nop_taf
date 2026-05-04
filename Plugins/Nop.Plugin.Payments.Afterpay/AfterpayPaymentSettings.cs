using Nop.Core.Configuration;

namespace Nop.Plugin.Payments.Afterpay
{
	public class AfterpayPaymentSettings : ISettings
	{
		public string CurrencyCode { get; set; }
		public string MerchantCode { get; set; }
		public string APIKey { get; set; }
		public string APIEndPoint { get; set; }
		public string ConfirmUrl { get; set; }
		public string CancelUrl { get; set; }
		public string JSSource { get; set; }
		public string LearnMore { get; set; }
		public string TandC { get; set; }
		public int TaskId { get; set; }
		public int PurgeAfter { get; set; }
		public decimal MinLimit { get; set; }
		public decimal MaxLimit { get; set; }
		public int MediaId { get; set; }
	}
}
