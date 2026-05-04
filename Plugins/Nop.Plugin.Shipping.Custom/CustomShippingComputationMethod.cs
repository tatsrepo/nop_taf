using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Routing;
using Nop.Core.Domain.Shipping;
using Nop.Core.Infrastructure;
using Nop.Core.Plugins;
using Nop.Services.Configuration;
using Nop.Services.Shipping;
using Nop.Services.Shipping.Tracking;

namespace Nop.Plugin.Shipping.Custom
{
	public class CustomShippingComputationMethod : BasePlugin, IShippingRateComputationMethod
	{
		ISettingService settingService;
		CustomShippingSettings settings;

		public CustomShippingComputationMethod()
		{
			settingService = EngineContext.Current.Resolve<ISettingService>();
			settings = EngineContext.Current.Resolve<CustomShippingSettings>();
		}

		public GetShippingOptionResponse GetShippingOptions(GetShippingOptionRequest getShippingOptionRequest)
		{

			if (getShippingOptionRequest == null)
				throw new ArgumentNullException("getShippingOptionRequest");

			var response = new GetShippingOptionResponse();

			if (getShippingOptionRequest.Items == null || getShippingOptionRequest.Items.Count == 0)
			{
				response.AddError("No shipment items");
				return response;
			}

			decimal? amount = 0;
			try
			{
				amount = ReturnFreightStatic(getShippingOptionRequest.Items, getShippingOptionRequest.ShippingAddress.City);
			}
			catch
			{ }

			response.ShippingOptions.Add(new ShippingOption
			{
				Name = settings.Name,
				Description = settings.Description,
				Rate = amount.Value,
			});
			return response;
		}

		public decimal? GetFixedRate(GetShippingOptionRequest getShippingOptionRequest)
		{
			try
			{
				return ReturnFreightStatic(getShippingOptionRequest.Items, getShippingOptionRequest.ShippingAddress.City);
			}
			catch
			{
				return null;
			}
        }

		public void GetConfigurationRoute(out string actionName, out string controllerName, out RouteValueDictionary routeValues)
		{
			actionName = "Configure";
			controllerName = "ShippingCustom";
			routeValues = new RouteValueDictionary() { { "Namespaces", "Nop.Plugin.Shipping.Custom.Controllers" }, { "area", null } };
		}

		public override void Install()
		{
			settings = new CustomShippingSettings()
			{
				Name = "Courier",
				Description = "Shipping by courier",
				EligibleCities = "Napier, Hasting, Hastings",
			};
			settingService.SaveSetting(settings);
			base.Install();
		}

		public override void Uninstall()
		{
			base.Uninstall();
		}

		public ShippingRateComputationMethodType ShippingRateComputationMethodType
		{
			get
			{
				return ShippingRateComputationMethodType.Offline;
			}
		}

		public IShipmentTracker ShipmentTracker
		{
			get
			{
				//uncomment a line below to return a general shipment tracker (finds an appropriate tracker by tracking number)
				return new GeneralShipmentTracker(EngineContext.Current.Resolve<ITypeFinder>());
				//return null;
			}
		}

		public decimal ReturnFreightStatic(IList<GetShippingOptionRequest.PackageItem> items, string city)
		{
			decimal NoOfPackage = 0;
			decimal smallpkg = 0;
			decimal medpkg = 0;
			int QtyCtr = 0;
			decimal weight = 0;
			decimal modvar = 0;
			decimal Totmodvar = 0;

			foreach (var it in items)
			{
				weight = it.ShoppingCartItem.Product.Weight * it.ShoppingCartItem.Quantity;
				if (it.ShoppingCartItem.Product.Weight <= 1750)
				{
					QtyCtr += it.ShoppingCartItem.Quantity;
				}
				else
				{
					if (weight > 0)
					{
						//if weight <= 5000 then small pkg
						//if pkg > 5000 and < 10,000 then med pkg
						// if weight > 10000, then full pkg
						if (weight < 18000)
						{
							if (weight >= 10000)
								NoOfPackage += 1;

							if (weight >= 5000 && weight < 10000)
								medpkg += 1;

							if (weight < 5000)
								smallpkg += 1;
						}
						else
						{
							modvar = weight % 18000;
							NoOfPackage += (weight - modvar) / 18000;
							Totmodvar += modvar;
						}

						//if (weight >= 9000 && weight <= 18000) NoOfPackage += 1;
						//else if (weight < 9000)
						//{
						//    smallpkg += 1;
						//}
						//else if (weight > 18000)
						//{
						//    modvar = weight % 18000;
						//    NoOfPackage += (weight - modvar) / 18000;
						//    Totmodvar += modvar;
						//}
					}
				}
			}
			if (QtyCtr > 0)
			{
				if (QtyCtr >= 12)
				{
					modvar = QtyCtr % 12;
					NoOfPackage += (QtyCtr - modvar) / 12;
					if (modvar > 0)
					{
						if (modvar >= 8)
							NoOfPackage += 1;

						if (modvar >= 3 && modvar < 8)
							medpkg += 1;

						if (modvar < 3)
							smallpkg += 1;
						//else NoOfPackage += 1;
					}
				}
				else
				{

					//change if > 8 then full package
					//if qtyctr >= 3 and < 8 thend med
					// if Qtyctr <= 3 and < 3 then small price 
					if (QtyCtr >= 8)
						NoOfPackage += 1;

					if (QtyCtr >= 3 && QtyCtr < 8)
						medpkg += 1;

					if (QtyCtr < 3)
						smallpkg += 1;
				}
			}
			if (Totmodvar > 0)
			{
				if (Totmodvar >= 10000)
					NoOfPackage += 1;

				if (Totmodvar >= 5000 && Totmodvar < 10000)
					medpkg += 1;

				if (Totmodvar < 5000)
					smallpkg += 1;
			}
			decimal retval = 0;

			//if (city.ToUpper() == "NAPIER" || city.ToUpper() == "HASTING" || city.ToUpper() == "HASTINGS")
			if (!string.IsNullOrEmpty(city) && settings.EligibleCities.ToLower().IndexOf(city.ToLower()) >= 0)
			{
				if (NoOfPackage > 0)
					retval = NoOfPackage * 5;

				if (smallpkg > 0)
					retval += smallpkg * 5;

				if (medpkg > 0)
					retval += medpkg * 5;
			}
			else
			{
				//for customer small=5, med = 7, full=9
				if (NoOfPackage > 0)
					retval = NoOfPackage * 9;

				if (smallpkg > 0)
					retval += smallpkg * 5;

				if (medpkg > 0)
					retval += medpkg * 7;
			}
			//if (smallpkg > 0) retval = retval + (smallpkg * 5);
			//pkg = Math.Round(NoOfPackage).ToString() + "#" + Math.Round(medpkg).ToString() + "#" + Math.Round(smallpkg).ToString();
			return retval;
		}
	}
}