using Nop.Web.Framework.Mvc;
using System.ComponentModel;

namespace Nop.Plugin.Payments.PayStation.Models
{
    public class ConfigurationModel : BaseNopModel
    {
        [DisplayName("PayStation Id")]
        public string PayStationId { get; set; }

        [DisplayName("Gateway Id")]
        public string GatewayId { get; set; }

        public string Url { get; set; }

        [DisplayName("Test Mode")]
        public bool TestMode { get; set; }

		[DisplayName("POS Payment Media Id")]
		public int MediaId { get; set; }
	}
}