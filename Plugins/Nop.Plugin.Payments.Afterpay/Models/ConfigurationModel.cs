using Nop.Web.Framework.Mvc;
using System.ComponentModel;
namespace Nop.Plugin.Payments.Afterpay.Models
{
	public class ConfigurationModel : BaseNopModel
	{
		[DisplayName("Currency Code")]
		public string CurrencyCode { get; set; }

		[DisplayName("Merchant Reference")]
		public string MerchantCode { get; set; }

		[DisplayName("Authentication Code ")]
		public string APIKey { get; set; }

		[DisplayName("Purge After")]
		public int PurgeAfter { get; set; }

		[DisplayName("API Endpoint")]
		public string APIEndPoint { get; set; }

		[DisplayName("Confirm URL")]
		public string ConfirmUrl { get; set; }

		[DisplayName("Cancel URL")]
		public string CancelUrl { get; set; }

		[DisplayName("Task Id")]
		public int TaskIdId { get; set; }

		[DisplayName("Afterpay.js URL")]
		public string JSSource { get; set; }

		[DisplayName("Learn More URL")]
		public string LearnMore { get; set; }

		[DisplayName("Terms & Conditions URL")]
		public string TandC { get; set; }

		[DisplayName("Minimum Amount")]
		public decimal MinLimit { get; set; }

		[DisplayName("Maximum Amount")]
		public decimal MaxLimit { get; set; }

		[DisplayName("POS Payment Media Id")]
		public int MediaId { get; set; }
	}
}
