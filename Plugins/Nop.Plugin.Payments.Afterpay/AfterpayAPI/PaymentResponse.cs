using System.Collections.Generic;

namespace Nop.Plugin.Payments.Afterpay.AfterpayAPI
{
	class PaymentResponse
	{
		public string id { get; set; }
		public string created { get; set; }
		public string status  { get; set; }
		public Money totalAmount { get; set; }
		public string merchantReference { get; set; }
		public List<PaymentEvent> events  { get; set; }
		public OrderDetails orderdetail { get; set; }
	}
}
