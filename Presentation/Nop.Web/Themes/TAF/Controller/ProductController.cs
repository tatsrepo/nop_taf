using Nop.Core.Domain.Catalog;
using Nop.Core.Domain.Customers;
using Nop.Web.Framework.Controllers;
using Nop.Web.Framework.Security.Captcha;
using Nop.Web.Models.Catalog;
using System;
using System.Web.Mvc;

namespace Nop.Web.Controllers
{
	public partial class ProductController : BasePublicController
	{
		#region Product reviews

		[HttpPost, ActionName("ProductReviews")]
		[FormValueRequired("add-review")]
		[CaptchaValidator]
		public ActionResult ProductReviewsAdd(int productId, ProductReviewsModel model, bool captchaValid)
		{
			var product = _productService.GetProductById(productId);
			if (product == null || product.Deleted || !product.Published || !product.AllowCustomerReviews)
				return RedirectToRoute("HomePage");

			if (_workContext.CurrentCustomer.IsGuest() && !_catalogSettings.AllowAnonymousUsersToReviewProduct)
			{
				ModelState.AddModelError("", _localizationService.GetResource("Reviews.OnlyRegisteredUsersCanWriteReviews"));
			}

			//save review
			int rating = model.AddProductReview.Rating;
			if (rating < 1 || rating > 5)
				rating = _catalogSettings.DefaultProductRatingValue;
			bool isApproved = !_catalogSettings.ProductReviewsMustBeApproved;

			var productReview = new ProductReview
			{
				ProductId = product.Id,
				CustomerId = _workContext.CurrentCustomer.Id,
				Title = model.AddProductReview.Title,
				ReviewText = model.AddProductReview.ReviewText,
				Rating = rating,
				HelpfulYesTotal = 0,
				HelpfulNoTotal = 0,
				IsApproved = isApproved,
				CreatedOnUtc = DateTime.UtcNow,
			};
			product.ProductReviews.Add(productReview);
			_productService.UpdateProduct(product);

			//update product totals
			_productService.UpdateProductReviewTotals(product);

			//notify store owner
			if (_catalogSettings.NotifyStoreOwnerAboutNewProductReviews)
				_workflowMessageService.SendProductReviewNotificationMessage(productReview, _localizationSettings.DefaultAdminLanguageId);

			//activity log
			_customerActivityService.InsertActivity("PublicStore.AddProductReview", _localizationService.GetResource("ActivityLog.PublicStore.AddProductReview"), product.Name);

			//raise event
			if (productReview.IsApproved)
				_eventPublisher.Publish(new ProductReviewApprovedEvent(productReview));

			PrepareProductReviewsModel(model, product);
			model.AddProductReview.Title = null;
			model.AddProductReview.ReviewText = null;

			model.AddProductReview.SuccessfullyAdded = true;
			if (!isApproved)
				model.AddProductReview.Result = _localizationService.GetResource("Reviews.SeeAfterApproving");
			else
				model.AddProductReview.Result = _localizationService.GetResource("Reviews.SuccessfullyAdded");

			return View(model);
		}
		#endregion
	}
}
