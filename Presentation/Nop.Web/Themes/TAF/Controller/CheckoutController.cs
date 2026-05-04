using Nop.Core.Domain.Configuration;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Orders;
using Nop.Core.Plugins;
using Nop.Services.Common;
using Nop.Services.Localization;
using Nop.Services.Orders;
using Nop.Services.Payments;
using Nop.Web.Models.Checkout;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace Nop.Web.Controllers
{
	public partial class CheckoutController : BasePublicController
	{
		public ActionResult Cancelled(int? orderId)
		{
			//model
			var model = new CheckoutCompletedModel
			{
				OrderId = (int)orderId,
				OnePageCheckoutEnabled = _orderSettings.OnePageCheckoutEnabled,
				OrderStatus = OrderStatus.Cancelled
			};
			return View(model);
		}

		public ActionResult Failure(int? orderId)
		{
			//model
			var model = new CheckoutCompletedModel
			{
				OrderId = (int)orderId,
				OnePageCheckoutEnabled = _orderSettings.OnePageCheckoutEnabled,
				OrderStatus = OrderStatus.Cancelled
			};
			return View(model);
		}

		public ActionResult AfterpayCancelled(int? orderId) //WDV022
		{
			//model
			var model = new CheckoutCompletedModel
			{
				OrderId = (int)orderId,
				OnePageCheckoutEnabled = _orderSettings.OnePageCheckoutEnabled,
				OrderStatus = OrderStatus.Cancelled
			};
			return View(model);
		}

		public ActionResult AfterpayFailure(int? orderId) //WDV022
		{
			//model
			var model = new CheckoutCompletedModel
			{
				OrderId = (int)orderId,
				OnePageCheckoutEnabled = _orderSettings.OnePageCheckoutEnabled,
				OrderStatus = OrderStatus.Cancelled
			};
			return View(model);
		}

		[NonAction]
		protected virtual CheckoutPaymentMethodModel PreparePaymentMethodModel(IList<ShoppingCartItem> cart, int filterByCountryId)
		{
			var model = new CheckoutPaymentMethodModel();

			//reward points
			if (_rewardPointsSettings.Enabled && !cart.IsRecurring())
			{
				int rewardPointsBalance = _workContext.CurrentCustomer.GetRewardPointsBalance();
				decimal rewardPointsAmountBase = _orderTotalCalculationService.ConvertRewardPointsToAmount(rewardPointsBalance);
				decimal rewardPointsAmount = _currencyService.ConvertFromPrimaryStoreCurrency(rewardPointsAmountBase, _workContext.WorkingCurrency);
				if (rewardPointsAmount > decimal.Zero &&
					_orderTotalCalculationService.CheckMinimumRewardPointsToUseRequirement(rewardPointsBalance))
				{
					model.DisplayRewardPoints = true;
					model.RewardPointsAmount = _priceFormatter.FormatPrice(rewardPointsAmount, true, false);
					model.RewardPointsBalance = rewardPointsBalance;
				}
			}

			//filter by country
			List<IPaymentMethod> paymentMethods = _paymentService
				.LoadActivePaymentMethods(_workContext.CurrentCustomer.Id, _storeContext.CurrentStore.Id, filterByCountryId)
				.Where(pm => pm.PaymentMethodType == PaymentMethodType.Standard || pm.PaymentMethodType == PaymentMethodType.Redirection)
				.Where(pm => !pm.HidePaymentMethod(cart))
				.ToList();

			decimal minLimit = 0;
			decimal maxLimit = 0;
			decimal? orderTotal = _orderTotalCalculationService.GetShoppingCartTotal(cart);

			foreach (var pm in paymentMethods)
			{
				if (pm.PluginDescriptor.FriendlyName.ToLower().Contains("afterpay"))
				{
					Setting maxSet = _settingService.GetSetting("afterpaypaymentsettings.maxlimit");
					if (maxSet != null)
					{
						Decimal.TryParse(maxSet.Value, out maxLimit);
						if (orderTotal.Value > maxLimit)
						{
							continue;
						}
					}

					Setting minSet = _settingService.GetSetting("afterpaypaymentsettings.minlimit");
					Decimal.TryParse(minSet.Value, out minLimit);
					if (orderTotal.Value < minLimit)
					{
						continue;
					}
				}

				if (cart.IsRecurring() && pm.RecurringPaymentType == RecurringPaymentType.NotSupported)
					continue;

				var pmModel = new CheckoutPaymentMethodModel.PaymentMethodModel
				{
					Name = pm.GetLocalizedFriendlyName(_localizationService, _workContext.WorkingLanguage.Id),
					PaymentMethodSystemName = pm.PluginDescriptor.SystemName,
					LogoUrl = pm.PluginDescriptor.GetLogoUrl(_webHelper)
				};
				//payment method additional fee
				decimal paymentMethodAdditionalFee = _paymentService.GetAdditionalHandlingFee(cart, pm.PluginDescriptor.SystemName);
				decimal rateBase = _taxService.GetPaymentMethodAdditionalFee(paymentMethodAdditionalFee, _workContext.CurrentCustomer);
				decimal rate = _currencyService.ConvertFromPrimaryStoreCurrency(rateBase, _workContext.WorkingCurrency);
				if (rate > decimal.Zero)
					pmModel.Fee = _priceFormatter.FormatPaymentMethodAdditionalFee(rate, true);

				model.PaymentMethods.Add(pmModel);
			}

			//find a selected (previously) payment method
			var selectedPaymentMethodSystemName = _workContext.CurrentCustomer.GetAttribute<string>(
				SystemCustomerAttributeNames.SelectedPaymentMethod,
				_genericAttributeService, _storeContext.CurrentStore.Id);
			if (!String.IsNullOrEmpty(selectedPaymentMethodSystemName))
			{
				var paymentMethodToSelect = model.PaymentMethods.ToList()
					.Find(pm => pm.PaymentMethodSystemName.Equals(selectedPaymentMethodSystemName, StringComparison.InvariantCultureIgnoreCase));
				if (paymentMethodToSelect != null)
					paymentMethodToSelect.Selected = true;
			}
			//if no option has been selected, let's do it for the first one
			if (model.PaymentMethods.FirstOrDefault(so => so.Selected) == null)
			{
				var paymentMethodToSelect = model.PaymentMethods.FirstOrDefault();
				if (paymentMethodToSelect != null)
					paymentMethodToSelect.Selected = true;
			}

			return model;
		}
	}
}