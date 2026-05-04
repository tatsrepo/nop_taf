namespace Nop.Plugin.Payments.Laybuy.LaybuyAPI
{
	class OrderResponse
	{
		public string result { get; set; }
		public string error { get; set; }
		public string token { get; set; }
		public string paymentUrl { get; set; }
	}
}
