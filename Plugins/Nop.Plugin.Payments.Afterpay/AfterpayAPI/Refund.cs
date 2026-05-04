using Nop.Web.Framework.Mvc;
using System.Runtime.Serialization;

namespace Nop.Plugin.Payments.Afterpay.AfterpayAPI
{
	class Refund : BaseNopModel
	{
		public string id { get; set; }
		public string refundedAt { get; set; }
		public string merchantReference { get; set; }
		public Money amount { get; set; }
	}
}
