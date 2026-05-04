using System;
using System.Collections.Generic;
using System.Web.Mvc;
using Nop.Core.Domain.Catalog;
using Nop.Web.Framework;
using Nop.Web.Framework.Mvc;
using Nop.Web.Models.Common;
using Nop.Web.Models.Media;

namespace Nop.Web.Models.Catalog
{
	public partial class ProductDetailsModel : BaseNopEntityModel
	{
		public ProductDetailsModel()
		{
			DefaultPictureModel = new PictureModel();
			PictureModels = new List<PictureModel>();
			GiftCard = new GiftCardModel();
			ProductPrice = new ProductPriceModel();
			AddToCart = new AddToCartModel();
			ProductAttributes = new List<ProductAttributeModel>();
			AssociatedProducts = new List<ProductDetailsModel>();
			VendorModel = new VendorBriefInfoModel();
			Breadcrumb = new ProductBreadcrumbModel();
			ProductTags = new List<ProductTagModel>();
			ProductSpecifications = new List<ProductSpecificationModel>();
			ProductManufacturers = new List<ManufacturerModel>();
			ProductReviewOverview = new ProductReviewOverviewModel();
			TierPrices = new List<TierPriceModel>();
			ProductFeatures = new List<FeatureTechnologyModel>();
			ProductTechnology = new List<FeatureTechnologyModel>();
			ProductReviewsModel = new ProductReviewsModel();
		}

		//picture(s)
		public bool DefaultPictureZoomEnabled { get; set; }
		public PictureModel DefaultPictureModel { get; set; }
		public IList<PictureModel> PictureModels { get; set; }

		public string Name { get; set; }
		public string ShortDescription { get; set; }
		public string FullDescription { get; set; }
		public string ProductTemplateViewPath { get; set; }
		public string MetaKeywords { get; set; }
		public string MetaDescription { get; set; }
		public string MetaTitle { get; set; }
		public string SeName { get; set; }

		public bool ShowSku { get; set; }
		public string Sku { get; set; }

		public bool ShowManufacturerPartNumber { get; set; }
		public string ManufacturerPartNumber { get; set; }

		public bool ShowGtin { get; set; }
		public string Gtin { get; set; }

		//WDV000 - Start
		public bool VideoReviewSw { get; set; }
		public string VideoReviewUrl { get; set; }

		public bool IsNew { get; set; }

		public bool IsSale { get; set; }

		public ProductReviewsModel ProductReviewsModel{ get; set; }
		//WDV000 - End

		public string AdminComment { get; set; }

		public bool ShowVendor { get; set; }
		public VendorBriefInfoModel VendorModel { get; set; }

		public bool HasSampleDownload { get; set; }

		public GiftCardModel GiftCard { get; set; }

		public bool IsShipEnabled { get; set; }
		public bool IsFreeShipping { get; set; }
		public bool FreeShippingNotificationEnabled { get; set; }
		public string DeliveryDate { get; set; }


		public bool IsRental { get; set; }
		public DateTime? RentalStartDate { get; set; }
		public DateTime? RentalEndDate { get; set; }

		public string StockAvailability { get; set; }

		public bool DisplayBackInStockSubscription { get; set; }

		public bool EmailAFriendEnabled { get; set; }
		public bool CompareProductsEnabled { get; set; }

		public string PageShareCode { get; set; }

		public ProductPriceModel ProductPrice { get; set; }

		public AddToCartModel AddToCart { get; set; }

		public ProductBreadcrumbModel Breadcrumb { get; set; }

		public IList<ProductTagModel> ProductTags { get; set; }

		public IList<ProductAttributeModel> ProductAttributes { get; set; }

		public IList<ProductSpecificationModel> ProductSpecifications { get; set; }

		public IList<ManufacturerModel> ProductManufacturers { get; set; }

		public ProductReviewOverviewModel ProductReviewOverview { get; set; }

		public IList<TierPriceModel> TierPrices { get; set; }

		public IList<FeatureTechnologyModel> ProductFeatures { get; set; }
		public IList<FeatureTechnologyModel> ProductTechnology { get; set; }

		//a list of associated products. For example, "Grouped" products could have several child "simple" products
		public IList<ProductDetailsModel> AssociatedProducts { get; set; }

		#region Nested Classes

		public partial class ProductBreadcrumbModel : BaseNopModel
		{
			public ProductBreadcrumbModel()
			{
				CategoryBreadcrumb = new List<CategorySimpleModel>();
				HeaderLinks = new HeaderLinksModel();
			}

			public bool Enabled { get; set; }
			public int ProductId { get; set; }
			public string ProductName { get; set; }
			public string ProductSeName { get; set; }
			public IList<CategorySimpleModel> CategoryBreadcrumb { get; set; }

			public HeaderLinksModel HeaderLinks { get; set; }
		}

		public partial class AddToCartModel : BaseNopModel
		{
			public AddToCartModel()
			{
				this.AllowedQuantities = new List<SelectListItem>();
			}
			public int ProductId { get; set; }

			[NopResourceDisplayName("Products.Qty")]
			public int EnteredQuantity { get; set; }

			[NopResourceDisplayName("Products.EnterProductPrice")]
			public bool CustomerEntersPrice { get; set; }
			[NopResourceDisplayName("Products.EnterProductPrice")]
			public decimal CustomerEnteredPrice { get; set; }
			public String CustomerEnteredPriceRange { get; set; }

			public bool DisableBuyButton { get; set; }
			public bool DisableWishlistButton { get; set; }
			public List<SelectListItem> AllowedQuantities { get; set; }

			//rental
			public bool IsRental { get; set; }

			//pre-order
			public bool AvailableForPreOrder { get; set; }
			public DateTime? PreOrderAvailabilityStartDateTimeUtc { get; set; }

			//updating existing shopping cart item?
			public int UpdatedShoppingCartItemId { get; set; }
		}

		public partial class ProductPriceModel : BaseNopModel
		{
			/// <summary>
			/// The currency (in 3-letter ISO 4217 format) of the offer price 
			/// </summary>
			public string CurrencyCode { get; set; }

			public string OldPrice { get; set; }

			public string Price { get; set; }
			
			public string Laybuy_Price { get; set; } //WDV016
			public string Afterpay_Price { get; set; } //WDV025

			public string PriceWithDiscount { get; set; }

			public decimal PriceValue { get; set; }
			public decimal PriceWithDiscountValue { get; set; }

			public bool CustomerEntersPrice { get; set; }

			public bool CallForPrice { get; set; }

			public int ProductId { get; set; }

			public bool HidePrices { get; set; }

			//rental
			public bool IsRental { get; set; }
			public string RentalPrice { get; set; }

			/// <summary>
			/// A value indicating whether we should display tax/shipping info (used in Germany)
			/// </summary>
			public bool DisplayTaxShippingInfo { get; set; }
			/// <summary>
			/// PAngV baseprice (used in Germany)
			/// </summary>
			public string BasePricePAngV { get; set; }
		}

		public partial class GiftCardModel : BaseNopModel
		{
			public bool IsGiftCard { get; set; }

			[NopResourceDisplayName("Products.GiftCard.RecipientName")]
			[AllowHtml]
			public string RecipientName { get; set; }
			[NopResourceDisplayName("Products.GiftCard.RecipientEmail")]
			[AllowHtml]
			public string RecipientEmail { get; set; }
			[NopResourceDisplayName("Products.GiftCard.SenderName")]
			[AllowHtml]
			public string SenderName { get; set; }
			[NopResourceDisplayName("Products.GiftCard.SenderEmail")]
			[AllowHtml]
			public string SenderEmail { get; set; }
			[NopResourceDisplayName("Products.GiftCard.Message")]
			[AllowHtml]
			public string Message { get; set; }

			public GiftCardType GiftCardType { get; set; }
		}

		public partial class TierPriceModel : BaseNopModel
		{
			public string Price { get; set; }
			public int Quantity { get; set; }
		}

		public partial class ProductAttributeModel : BaseNopEntityModel
		{
			public ProductAttributeModel()
			{
				AllowedFileExtensions = new List<string>();
				Values = new List<ProductAttributeValueModel>();
			}

			public int ProductId { get; set; }
			public int ProductAttributeId { get; set; }
			public string Name { get; set; }
			public string Description { get; set; }
			public string TextPrompt { get; set; }
			public bool IsRequired { get; set; }

			/// <summary>
			/// Default value for textboxes
			/// </summary>
			public string DefaultValue { get; set; }
			/// <summary>
			/// Selected day value for datepicker
			/// </summary>
			public int? SelectedDay { get; set; }
			/// <summary>
			/// Selected month value for datepicker
			/// </summary>
			public int? SelectedMonth { get; set; }
			/// <summary>
			/// Selected year value for datepicker
			/// </summary>
			public int? SelectedYear { get; set; }

			/// <summary>
			/// Allowed file extensions for customer uploaded files
			/// </summary>
			public IList<string> AllowedFileExtensions { get; set; }

			public AttributeControlType AttributeControlType { get; set; }

			public IList<ProductAttributeValueModel> Values { get; set; }

		}

		public partial class ProductAttributeValueModel : BaseNopEntityModel
		{
			public ProductAttributeValueModel()
			{
				PictureModel = new PictureModel();
			}

			public string Name { get; set; }
			public string ColorSquaresRgb { get; set; }
			public string PriceAdjustment { get; set; }
			public decimal PriceAdjustmentValue { get; set; }
			public bool IsPreSelected { get; set; }
			public bool? noShow { get; set; }

			//picture model is used when we want to override a default product picture when some attribute is selected
			public PictureModel PictureModel { get; set; }
		}

		public class FeatureTechnologyModel : BaseNopEntityModel
		{
			public int ProductId { get; set; }
			public int DisplayOrder { get; set; }
			public string Description { get; set; }
			public string FeatureTech { get; set; }
			public int PictureId { get; set; }
			public PictureModel TPictureModel { get; set; }
		}

		#endregion
	}
}