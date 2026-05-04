using System.Collections.Generic;

namespace Nop.Plugin.Payments.Laybuy.LaybuyAPI
{
	public class OrderRequest
	{
		public decimal amount { get; set; }
		public string currency { get; set; }
		public string returnUrl { get; set; }
		public string merchantReference { get; set; }
		public customerData customer { get; set; }
		public billingAddressData billingAddress { get; set; }
		public shippingAddressData shippingAddress { get; set; }
		public List<itemsData> items { get; set; }
	}

	public class customerData
	{
		public string firstName { get; set; }
		public string lastName { get; set; }
		public string email { get; set; }
		public string phone { get; set; }
	}

	public class billingAddressData
	{
		public string name { get; set; }
		public string phone { get; set; }
		public string address1 { get; set; }
		public string address2 { get; set; }
		public string city { get; set; }
		public string postcode { get; set; }
		public string country { get; set; }
	}

	public class shippingAddressData
	{
		public string name { get; set; }
		public string phone { get; set; }
		public string address1 { get; set; }
		public string address2 { get; set; }
		public string city { get; set; }
		public string postcode { get; set; }
		public string country { get; set; }
	}

	public class itemsData
	{
		public string id { get; set; }
		public string description { get; set; }
		public int quantity { get; set; }
		public decimal price { get; set; }
	}
}
