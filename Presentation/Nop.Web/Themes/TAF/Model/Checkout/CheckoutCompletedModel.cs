using Nop.Core.Domain.Orders;
using Nop.Web.Framework.Mvc;

namespace Nop.Web.Models.Checkout
{
	public partial class CheckoutCompletedModel : BaseNopModel
	{
		public OrderStatus OrderStatus { get; set; }
	}
}