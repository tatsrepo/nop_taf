using Nop.Core.Configuration;

namespace Nop.Plugin.Payments.PayStation
{
    public class PayStationPaymentSettings : ISettings
    {
        public string PayStationId { get; set; }
        public string GatewayId { get; set; }
        public string Url { get; set; }
        public bool TestMode { get; set; }
        public int TaskId { get; set; }
		public int MediaId { get; set; }
	}
}
