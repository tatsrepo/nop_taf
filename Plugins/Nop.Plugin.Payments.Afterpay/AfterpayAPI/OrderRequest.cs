using System.Collections.Generic;

namespace Nop.Plugin.Payments.Afterpay.AfterpayAPI
{
	class OrderRequest
	{
		public Money totalAmount { get; set; }
		public Consumer consumer { get; set; }
		public Contact billing { get; set; }
		public Contact shipping { get; set; }
		public Courier courier { get; set; }
		public string description { get; set; }
		public List<Item> items { get; set; }
		public List<Discount> discounts { get; set; }
		public Redirect merchant { get; set; }
		public string merchantReference { get; set; }
		public Money taxAmount { get; set; }
		public Money shippingAmount { get; set; }
	}
}
