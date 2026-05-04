using System.Linq;
using System.Web.Mvc;
using Nop.Core;
using Nop.Core.Domain.Catalog;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Orders;
using Nop.Core.Infrastructure;
using Nop.Services.Catalog;
using Nop.Web.Framework.Security;
using Nop.Web.Models.Common;

namespace Nop.Web.Controllers
{
    public partial class HomeController : BasePublicController
    {
		private readonly IWorkContext _workContext;
		private readonly CatalogSettings _catalogSettings;
		private readonly ICompareProductsService _compareProductsService;


		public HomeController(IWorkContext workContext, CatalogSettings catalogSettings, ICompareProductsService compareProductsService)
		{
			_workContext = workContext;
			_catalogSettings = catalogSettings;
			_compareProductsService = compareProductsService;
        }

		[NopHttpsRequirement(SslRequirement.No)]
        public ActionResult Index()
        {
			var customer = _workContext.CurrentCustomer;
			if (customer != null)
			{
				var model = new HeaderLinksModel();

				model.CompareProductsEnabled = _catalogSettings.CompareProductsEnabled;
				model.CompareProductsItems = _compareProductsService.GetComparedProducts().Count;

                model.IsAuthenticated = customer.Id > 0;
				model.WishlistEnabled = true;

				if (customer.HasShoppingCartItems)
				{
					model.WishlistItems = customer.ShoppingCartItems
						.Where(sci => sci.ShoppingCartType == ShoppingCartType.Wishlist)
						.ToList()
						.Count;
				}
				return View(model);
			}
			return View();
        }
    }
}
