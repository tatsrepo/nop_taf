namespace Nop.Plugin.Payments.Laybuy.LaybuyAPI
{
	class ConfirmOrderResponse
	{
		public string result { get; set; }
		public string error { get; set; }
		public int orderId { get; set; }
	}
}
