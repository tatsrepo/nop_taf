using System;
using System.Web.Mvc;
using Nop.Core.Domain.Common;
using Nop.Core.Domain.Customers;
using Nop.Plugin.Misc.CorpQueryPlugin.Models;
using Nop.Services.Common;
using Nop.Services.Customers;
using Nop.Web.Framework.Security;
using Nop.Web.Models.Customer;

namespace Nop.Web.Controllers
{
	public partial class CustomerController : BasePublicController
	{
		#region Login

		[NopHttpsRequirement(SslRequirement.Yes)]
		public ActionResult Login(bool? checkoutAsGuest)
		{
			var model = new LoginModel();
			model.UsernamesEnabled = _customerSettings.UsernamesEnabled;
			model.CheckoutAsGuest = checkoutAsGuest.GetValueOrDefault();
			model.DisplayCaptcha = _captchaSettings.Enabled && _captchaSettings.ShowOnLoginPage;
			return View(model);
		}

		[HttpPost]
		public ActionResult Login(LoginModel model, string returnUrl)
		{
			ModelState.Clear();
			if (_customerSettings.UsernamesEnabled && model.Username != null)
			{
				model.Username = model.Username.Trim();
			}
			var loginResult = _customerRegistrationService.ValidateCustomer(_customerSettings.UsernamesEnabled ? model.Username : model.Email, model.Password);

			switch (loginResult)
			{
				case CustomerLoginResults.Successful:
					{
						var customer = _customerService.GetCustomerByEmailOrCardNumber(model.Email);

						//migrate shopping cart
						_shoppingCartService.MigrateShoppingCart(_workContext.CurrentCustomer, customer, true);

						//sign in new customer
						_authenticationService.SignIn(customer, model.RememberMe);

						//activity log
						_customerActivityService.InsertActivity("PublicStore.Login", _localizationService.GetResource("ActivityLog.PublicStore.Login"), customer);

						if (String.IsNullOrEmpty(returnUrl) || !Url.IsLocalUrl(returnUrl))
							return RedirectToRoute("HomePage");

						return Redirect(returnUrl);
					}
				case CustomerLoginResults.CustomerNotExist:
					ModelState.AddModelError("", _localizationService.GetResource("Account.Login.WrongCredentials.CustomerNotExist"));
					break;
				case CustomerLoginResults.Deleted:
					ModelState.AddModelError("", _localizationService.GetResource("Account.Login.WrongCredentials.Deleted"));
					break;
				case CustomerLoginResults.NotActive:
					ModelState.AddModelError("", _localizationService.GetResource("Account.Login.WrongCredentials.NotActive"));
					break;
				case CustomerLoginResults.NotRegistered:
					ModelState.AddModelError("", _localizationService.GetResource("Account.Login.WrongCredentials.NotRegistered"));
					break;
				case CustomerLoginResults.WrongPassword:
				default:
					ModelState.AddModelError("", _localizationService.GetResource("Account.Login.WrongCredentials"));
					break;
			}

			//If we got this far, something failed, redisplay form
			model.UsernamesEnabled = _customerSettings.UsernamesEnabled;
			model.DisplayCaptcha = _captchaSettings.Enabled && _captchaSettings.ShowOnLoginPage;
			return View(model);
		}

		#endregion Login

		#region ClubFit
		public ActionResult ClubFit()
		{
			return View();
		}

		[HttpPost]
		public ActionResult ClubFit(ClubFitModel model)
		{
			if (Session["ClubFitRegistration"] != null)
				return Redirect("/clubfitregistration");

			if (!ModelState.IsValid)
				return View();

			if (_customerService.GetCustomerByEmailOrCardNumber(model.CardNumber) != null)
			{
				ModelState.AddModelError("CardNumber", "You are already registered");
				return View();
			}

			var result = _corpQueryService.GetCustomerFromAltCode(model.CardNumber, -1);

			if (result == null)
			{
				ModelState.AddModelError("CardNumber", "Sorry. We can't find you in our system.");
				return View();
			}

			if (_customerService.GetCustomeByPosID(result.CustomerNumber) != null)
			{
				ModelState.AddModelError("CardNumber", "You are already registered");
				return View();
			}

			if (model.LastName.Trim().ToLower() != result.LastName.Trim().ToLower())
			{
				ModelState.AddModelError("LastName", "Your LastName did not match our records");
				return View();
			}
			Session["ClubFitRegistration"] = result;
			return Redirect("/clubfitregistration");
		}
		#endregion ClubFit

		#region ClubFit Registration
		public ActionResult ClubFitRegistration()
		{
			if (Session["ClubFitRegistration"] == null)
				return Redirect("/clubfit");

			var result = (CustomerQueryResult)Session["ClubFitRegistration"];

			var model = new RegisterModel
			{
				FirstName = result.FirstName,
				LastName = result.LastName,
				Email = result.EmailAddress,
				MobileNo = result.MobileNumber,
				Fax = result.Fax,
				StreetAddress = result.StreetAddress,
				StreetAddress2 = result.StreetAddress2,
				City = result.City,
				ZipPostalCode = result.ZipPostalCode,
				DateOfBirthDay = result.DateOfBirth.Day,
				DateOfBirthMonth = result.DateOfBirth.Month,
				DateOfBirthYear = result.DateOfBirth.Year,
			};
			PrepareCustomerRegisterModel(model, false);
			PopulateClubFitRegistration(model);
			return View(model);
		}

		[HttpPost]
		public ActionResult ClubFitRegistration(RegisterModel model)
		{
			PopulateClubFitRegistration(model);

			if (Session["ClubFitRegistration"] == null)
				return Redirect("/clubfit");

			if (!ModelState.IsValid)
				return View();

			var result = (CustomerQueryResult)Session["ClubFitRegistration"];

			var customer = _workContext.CurrentCustomer;

			//WDV008-Start
			//if (result.CustomerType == 99)
			//{
			//	var roles = new List<CustomerRole>();
			//	foreach (CustomerRole role in roles)
			//	{
			//		if (role.SystemName == SystemCustomerRoleNames.HealthProfessionals)
			//		{
			//			customer.CustomerRoles.Add(role);
			//		}
			//	}
			//}
			//WDV008-End

			var registration = new CustomerRegistrationRequest(customer, model.Email, model.Email, model.Password, PasswordFormat.Hashed);

			var registrationResult = _customerRegistrationService.RegisterCustomer(registration);

			if (registrationResult.Success)
			{
				customer.PosId = result.CustomerNumber;
				customer.CardNumber = result.AltCode;
				customer.LoyaltyPoints = result.Points;

				customer.StorId = model.StorId;
				customer.AltStorId = model.AltStorId;

				if (_customerSettings.DateOfBirthEnabled)
				{
					DateTime? dateOfBirth = null;

					try
					{
						dateOfBirth = new DateTime(model.DateOfBirthYear.Value, model.DateOfBirthMonth.Value, model.DateOfBirthDay.Value);
					}
					catch
					{ }
					_genericAttributeService.SaveAttribute(customer, SystemCustomerAttributeNames.DateOfBirth, dateOfBirth);
				}

				_genericAttributeService.SaveAttribute(customer, SystemCustomerAttributeNames.Gender, model.Gender);
				_genericAttributeService.SaveAttribute(customer, SystemCustomerAttributeNames.FirstName, model.FirstName);
				_genericAttributeService.SaveAttribute(customer, SystemCustomerAttributeNames.LastName, model.LastName);
				_genericAttributeService.SaveAttribute(customer, SystemCustomerAttributeNames.StreetAddress, model.StreetAddress);
				_genericAttributeService.SaveAttribute(customer, SystemCustomerAttributeNames.StreetAddress2, model.StreetAddress2);
				_genericAttributeService.SaveAttribute(customer, SystemCustomerAttributeNames.City, model.City);
				_genericAttributeService.SaveAttribute(customer, SystemCustomerAttributeNames.ZipPostalCode, model.ZipPostalCode);
				_genericAttributeService.SaveAttribute(customer, SystemCustomerAttributeNames.Phone, model.Phone);
				_genericAttributeService.SaveAttribute(customer, SystemCustomerAttributeNames.MobileNo, model.MobileNo);
				_genericAttributeService.SaveAttribute(customer, SystemCustomerAttributeNames.Fax, result.Fax);

				var defaultAddress = new Address()
				{
					FirstName = customer.GetAttribute<string>(SystemCustomerAttributeNames.LastName),
					LastName = customer.GetAttribute<string>(SystemCustomerAttributeNames.LastName),
					Email = customer.Email,
					Company = customer.GetAttribute<string>(SystemCustomerAttributeNames.Company),
					City = customer.GetAttribute<string>(SystemCustomerAttributeNames.City),
					Address1 = customer.GetAttribute<string>(SystemCustomerAttributeNames.StreetAddress),
					Address2 = customer.GetAttribute<string>(SystemCustomerAttributeNames.StreetAddress2),
					ZipPostalCode = customer.GetAttribute<string>(SystemCustomerAttributeNames.ZipPostalCode),
					CountryId = (int?)1,
					PhoneNumber = customer.GetAttribute<string>(SystemCustomerAttributeNames.Phone),
					FaxNumber = customer.GetAttribute<string>(SystemCustomerAttributeNames.Fax),
					MobileNo = customer.GetAttribute<string>(SystemCustomerAttributeNames.MobileNo),
					CreatedOnUtc = customer.CreatedOnUtc

				};

				if (_addressService.IsAddressValid(defaultAddress))
				{
					//some validation
					if (defaultAddress.CountryId == 0)
						defaultAddress.CountryId = (int?)1;
					if (defaultAddress.StateProvinceId == 0)
						defaultAddress.StateProvinceId = null;
					//set default address
					customer.Addresses.Add(defaultAddress);
					customer.BillingAddress = defaultAddress;
					customer.ShippingAddress = defaultAddress;
					_customerService.UpdateCustomer(customer);
				}

				_authenticationService.SignIn(customer, true);

				return RedirectToRoute("RegisterResult", new { resultId = (int)UserRegistrationType.Standard });
			}
			else
			{
				foreach (var error in registrationResult.Errors)
					ModelState.AddModelError(String.Empty, error);
			}
			return View(model);
		}

		RegisterModel PopulateClubFitRegistration(RegisterModel model)
		{
			//model.AvailableStores = GetStores();
			return model;
		}

		//List<SelectListItem> GetStores()
		//{
		//	var list = new List<SelectListItem>();
		//	list.Add(new SelectListItem { Text = "--Select--" });

		//	list.AddRange(_cmsService.GetStore_All()
		//		.Select(s => new SelectListItem { Text = s.Name, Value = s.Id.ToString() })
		//	);
		//	return list;
		//}

		#endregion ClubFit Registration

		#region Customer Info
		[NopHttpsRequirement(SslRequirement.Yes)]
		public ActionResult Info()
		{
			if (!_workContext.CurrentCustomer.IsRegistered())
				return new HttpUnauthorizedResult();

			var customer = _workContext.CurrentCustomer;

			var model = new CustomerInfoModel();
			PrepareCustomerInfoModel(model, customer, false);
			model.LoyaltyPoints = customer.LoyaltyPoints;

			return View(model);
		}
		#endregion Customer Info

		#region HealthPro
		public ActionResult HealthPro()
		{
			return View();
		}

		[HttpPost]
		public ActionResult HealthPro(HealthProModel model)
		{
			return View(model);
		}
		#endregion HealthPro
	}
}