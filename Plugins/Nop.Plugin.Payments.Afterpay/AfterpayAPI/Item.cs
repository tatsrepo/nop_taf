namespace Nop.Plugin.Payments.Afterpay.AfterpayAPI
{
	class Item
	{
		public string name { get; set; }
		public string sku { get; set; }
		public int quantity { get; set; }
		public Money price { get; set; }
	}
}
