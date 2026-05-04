using Nop.Web.Framework.Mvc;

namespace Nop.Web.Models.Checkout
{
    public partial class CheckoutCompletedModel : BaseNopModel
    {
        public int OrderId { get; set; }

		//WDV007
		public decimal OrderAmt { get; set; }
		public bool OnePageCheckoutEnabled { get; set; }
	}
}