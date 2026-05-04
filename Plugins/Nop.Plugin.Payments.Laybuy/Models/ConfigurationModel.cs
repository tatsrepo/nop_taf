using Nop.Web.Framework.Mvc;
using System.ComponentModel;
namespace Nop.Plugin.Payments.Laybuy.Models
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

		[DisplayName("Create Order Endpoint")]
		public string OrderEndPoint { get; set; }

		[DisplayName("Return URL")]
		public string ReturnUrl { get; set; }

		[DisplayName("Confirm Order Endpoint")]
		public string ConfirmEndPoint { get; set; }

		[DisplayName("Task Id")]
		public int TaskIdId { get; set; }

		[DisplayName("POS Payment Media Id")]
		public int MediaId { get; set; }
	}
}
