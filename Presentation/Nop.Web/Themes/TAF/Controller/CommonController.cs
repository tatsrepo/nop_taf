using Nop.Core.Caching;
using Nop.Core.Domain.Catalog;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Orders;
using Nop.Services.Common;
using Nop.Services.Customers;
using Nop.Services.Localization;
using Nop.Services.Orders;
using Nop.Services.Security;
using Nop.Services.Seo;
using Nop.Web.Infrastructure.Cache;
using Nop.Web.Models.Catalog;
using Nop.Web.Models.Common;
using Nop.Web.Themes.TAF.Model.Common;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace Nop.Web.Controllers
{
	public partial class CommonController : BasePublicController
	{
		//TAF Top Header Links (WDV)
		[ChildActionOnly]
		public ActionResult TopHeader()
		{
			var customer = _workContext.CurrentCustomer;

			var model = new HeaderLinksModel
			{
				IsAuthenticated = customer.IsRegistered(),
				CustomerEmailUsername = customer.IsRegistered() ? (_customerSettings.UsernamesEnabled ? customer.Username : customer.Email) : "",

				ImpersonatedCustomerEmailUsername = customer.IsRegistered() ? (_customerSettings.UsernamesEnabled ? customer.Username : customer.Email) : "",
				IsCustomerImpersonated = _workContext.OriginalCustomerIfImpersonated != null,
				DisplayAdminLink = _permissionService.Authorize(StandardPermissionProvider.AccessAdminPanel),
			};
			//WDV008
			//model.IsHealthPro = IsHealthPro();
			return PartialView(model);
		}

		[ChildActionOnly]
		public ActionResult BurgerMenu()
		{
			var model = new BurgerMenuModel();
			var customer = _workContext.CurrentCustomer;
			var unreadMessageCount = GetUnreadPrivateMessages();
			var unreadMessage = string.Empty;
			var alertMessage = string.Empty;

			if (unreadMessageCount > 0)
			{
				unreadMessage = string.Format(_localizationService.GetResource("PrivateMessages.TotalUnread"), unreadMessageCount);

				//notifications here
				if (_forumSettings.ShowAlertForPM && !customer.GetAttribute<bool>(SystemCustomerAttributeNames.NotifiedAboutNewPrivateMessages, _storeContext.CurrentStore.Id))
				{
					_genericAttributeService.SaveAttribute(customer, SystemCustomerAttributeNames.NotifiedAboutNewPrivateMessages, true, _storeContext.CurrentStore.Id);
					alertMessage = string.Format(_localizationService.GetResource("PrivateMessages.YouHaveUnreadPM"), unreadMessageCount);
				}
			}

			//HeaderLinks
			model.headerLinksModel = new HeaderLinksModel
			{
				IsAuthenticated = customer.IsRegistered(),
				CustomerEmailUsername = customer.IsRegistered() ? (_customerSettings.UsernamesEnabled ? customer.Username : customer.Email) : "",
				ShoppingCartEnabled = _permissionService.Authorize(StandardPermissionProvider.EnableShoppingCart),
				WishlistEnabled = _permissionService.Authorize(StandardPermissionProvider.EnableWishlist),
				AllowPrivateMessages = customer.IsRegistered() && _forumSettings.AllowPrivateMessages,
				UnreadPrivateMessages = unreadMessage,
				AlertMessage = alertMessage,
				//WDV008
				//IsHealthPro = IsHealthPro()
			};

			//performance optimization (use "HasShoppingCartItems" property)
			if (customer.HasShoppingCartItems)
			{
				model.headerLinksModel.ShoppingCartItems = customer.ShoppingCartItems
					.Where(sci => sci.ShoppingCartType == ShoppingCartType.ShoppingCart)
					.LimitPerStore(_storeContext.CurrentStore.Id)
					.ToList()
					.GetTotalProducts();
				model.headerLinksModel.WishlistItems = customer.ShoppingCartItems
					.Where(sci => sci.ShoppingCartType == ShoppingCartType.Wishlist)
					.LimitPerStore(_storeContext.CurrentStore.Id)
					.ToList()
					.GetTotalProducts();
			}

			//TopMenu
			//categories
			string categoryCacheKey = string.Format(ModelCacheEventConsumer.CATEGORY_MENU_MODEL_KEY,
				_workContext.WorkingLanguage.Id,
				string.Join(",", _workContext.CurrentCustomer.GetCustomerRoleIds()),
				_storeContext.CurrentStore.Id);

			var cachedCategoriesModel = _cacheManager.Get(categoryCacheKey, () => PrepareCategorySimpleModels(0));

			//top menu topics
			string topicCacheKey = string.Format(ModelCacheEventConsumer.TOPIC_TOP_MENU_MODEL_KEY,
				_workContext.WorkingLanguage.Id, _storeContext.CurrentStore.Id);

			var cachedTopicModel = _cacheManager.Get(topicCacheKey, () =>
				_topicService.GetAllTopics(_storeContext.CurrentStore.Id)
				.Where(t => t.IncludeInTopMenu)
				.Select(t => new TopMenuModel.TopMenuTopicModel
				{
					Id = t.Id,
					Name = t.GetLocalized(x => x.Title),
					SeName = t.GetSeName()
				})
				.ToList()
			);
			model.topMenuModel = new TopMenuModel
			{
				Categories = cachedCategoriesModel,
				Topics = cachedTopicModel,
				RecentlyAddedProductsEnabled = _catalogSettings.RecentlyAddedProductsEnabled,
				BlogEnabled = _blogSettings.Enabled,
				ForumEnabled = _forumSettings.ForumsEnabled
			};

			return View(model);
		}

		[NonAction]
		protected virtual IList<CategorySimpleModel> PrepareCategorySimpleModels(int rootCategoryId, bool loadSubCategories = true, IList<Category> allCategories = null)
		{
			var result = new List<CategorySimpleModel>();

			//little hack for performance optimization.
			//we know that this method is used to load top and left menu for categories.
			//it'll load all categories anyway.
			//so there's no need to invoke "GetAllCategoriesByParentCategoryId" multiple times (extra SQL commands) to load childs
			//so we load all categories at once
			//if you don't like this implementation if you can uncomment the line below (old behavior) and comment several next lines (before foreach)
			//var categories = _categoryService.GetAllCategoriesByParentCategoryId(rootCategoryId);
			if (allCategories == null)
			{
				//load categories if null passed
				//we implemeneted it this way for performance optimization - recursive iterations (below)
				//this way all categories are loaded only once
				allCategories = _categoryService.GetAllCategories();
			}
			var categories = allCategories.Where(c => c.ParentCategoryId == rootCategoryId).ToList();

			foreach (var category in categories)
			{
				var categoryModel = new CategorySimpleModel
				{
					Id = category.Id,
					Name = category.GetLocalized(x => x.Name),
					SeName = category.GetSeName(),
					IncludeInTopMenu = category.IncludeInTopMenu
				};

				//product number for each category
				if (_catalogSettings.ShowCategoryProductNumber)
				{
					string cacheKey = string.Format(ModelCacheEventConsumer.CATEGORY_NUMBER_OF_PRODUCTS_MODEL_KEY,
						string.Join(",", _workContext.CurrentCustomer.GetCustomerRoleIds()),
						_storeContext.CurrentStore.Id,
						category.Id);
					categoryModel.NumberOfProducts = _cacheManager.Get(cacheKey, () =>
					{
						var categoryIds = new List<int>();
						categoryIds.Add(category.Id);
						//include subcategories
						if (_catalogSettings.ShowCategoryProductNumberIncludingSubcategories)
							categoryIds.AddRange(GetChildCategoryIds(category.Id));

						return _productService.GetCategoryProductNumber(categoryIds, _storeContext.CurrentStore.Id);
					});
				}

				if (loadSubCategories)
				{
					var subCategories = PrepareCategorySimpleModels(category.Id, loadSubCategories, allCategories);
					categoryModel.SubCategories.AddRange(subCategories);
				}
				result.Add(categoryModel);
			}

			return result;
		}

		[NonAction]
		protected virtual List<int> GetChildCategoryIds(int parentCategoryId)
		{
			string cacheKey = string.Format(ModelCacheEventConsumer.CATEGORY_CHILD_IDENTIFIERS_MODEL_KEY,
				parentCategoryId,
				string.Join(",", _workContext.CurrentCustomer.GetCustomerRoleIds()),
				_storeContext.CurrentStore.Id);
			return _cacheManager.Get(cacheKey, () =>
			{
				var categoriesIds = new List<int>();

				var categories = _categoryService.GetAllCategoriesByParentCategoryId(parentCategoryId);

				foreach (var category in categories)
				{
					categoriesIds.Add(category.Id);
					categoriesIds.AddRange(GetChildCategoryIds(category.Id));
				}
				return categoriesIds;
			});
		}

		//WDV007
		//private bool IsHealthPro()
		//{
		//    return _workContext.CurrentCustomer.IsInCustomerRole("HealthProfessionals");
		//}

		[HttpPost]
		[ValidateInput(false)]
		public ActionResult CheckProductToCart_Details(int productId)
		{
			var product = _productService.GetProductById(productId);

			string specAttr = string.Empty;

			foreach (ProductSpecificationAttribute spec in product.ProductSpecificationAttributes)
			{
				if (spec.CustomValue != null)
				{ 
					if (spec.CustomValue.ToLower().Contains("shoe only"))
					{
						specAttr = spec.CustomValue;
						break;
					}
				}
			}
			return Json(new {specs = specAttr});
		}

		//WDV030 TAS# 220233 - Auto unsubscribe for emails
		public ActionResult Unsubscribe(string emladdr, string from)
		{
			var customer = _customerService.GetCustomerByEmail(emladdr);
			if (customer != null)
			{
				if (_workContext.CurrentCustomer == null || _workContext.CurrentCustomer.CustomerGuid != customer.CustomerGuid)
					return RedirectToAction("Login", "Customer", new { ReturnUrl = "/Unsubscribe?emladdr=" + emladdr + "&from=" + from });

				if (_corpQueryService.UnsubscribeCustomer(emladdr, from, customer.PosId, customer.CardNumber))
					ViewBag.Message = "Your email (" + emladdr + ") has been removed from the mailing list.";
				else
					ViewBag.Message = "An error occurred. Please try again later.";
			}
			else
			{
				ViewBag.Message = "Sorry, your email (" + emladdr + ") is not in our mailing list.";
			}
			return View();
		}
	}
}