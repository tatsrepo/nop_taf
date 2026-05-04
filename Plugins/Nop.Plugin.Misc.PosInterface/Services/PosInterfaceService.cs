using Nop.Core.Domain.Catalog;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Orders;
using Nop.Plugin.Misc.PosInterface.Dto;
using Nop.Services.Catalog;
using Nop.Services.Common;
using Nop.Services.Configuration;
using Nop.Services.Customers;
using Nop.Services.Media;
using Nop.Services.Orders;
using System;
using System.Collections.Generic;
using System.Linq;
using Nop.Services.Seo;
using Nop.Services.Shipping;
using Nop.Plugin.Misc.PosInterface.Domain;
using Nop.Core.Domain.Payments;
using Nop.Core;

namespace Nop.Plugin.Misc.PosInterface.Services
{
	public partial class PosInterfaceService
	{
		AltLoggerService logger;
		IProductService productService;
		ICategoryService categoryService;
		ChangeTrackerService changeTrackerService;
		CatalogSettings catalogSettings;
		IProductAttributeService productAttributeService;
		ICheckoutAttributeService checkoutAttributeService;
		ICustomerService customerService;
		IOrderService orderService;
		IOrderProcessingService orderProcessingService;
		ISettingService settingService;
		IGenericAttributeService genericAttributeService;
		IUrlRecordService urlRecordService;
		IShipmentService shipmentService;
		PosInterfaceSettings settings;
		PosMappingService posMappingService;
		PosSizeRangeService posSizeRangeService;
		ISpecificationAttributeService specificationAttributeService;

		public PosInterfaceService(
			PosInterfaceSettings settings,
			AltLoggerService logger,
			IProductService productService,
			ICategoryService categoryService,
			ChangeTrackerService changeTrackerService,
			CatalogSettings catalogSettings,
			IProductAttributeService productAttributeService,
			ICheckoutAttributeService checkoutAttributeService,
			ICustomerService customerService,
			IOrderService orderService,
			IOrderProcessingService orderProcessingService,
			ISettingService settingService,
			IGenericAttributeService genericAttributeService,
			IUrlRecordService urlRecordService,
			IShipmentService shipmentService,
			PosMappingService posMappingService,
			PosSizeRangeService posSizeRangeService,
			ISpecificationAttributeService specificationAttributeService)
		{
			this.settings = settings;
			this.logger = logger;
			this.productService = productService;
			this.categoryService = categoryService;
			this.changeTrackerService = changeTrackerService;
			this.catalogSettings = catalogSettings;
			this.productAttributeService = productAttributeService;
			this.checkoutAttributeService = checkoutAttributeService;
			this.customerService = customerService;
			this.orderService = orderService;
			this.orderProcessingService = orderProcessingService;
			this.settingService = settingService;
			this.genericAttributeService = genericAttributeService;
			this.urlRecordService = urlRecordService;
			this.shipmentService = shipmentService;
			this.posMappingService = posMappingService;
			this.posSizeRangeService = posSizeRangeService;
			this.specificationAttributeService = specificationAttributeService;
		}

		public void Authenticate(string username, string password)
		{
			if (username != settings.Username || password != settings.Password)
				throw new ApplicationException("Authentication Failed");
		}

		public WebDto ExchangeInterfaceData(PosDto data)
		{
			if (data != null)
				ProcessIncoming(data);

			return PrepareOutgoing();
		}

		public bool UpdateInterfaceData(PosDto data)
		{
			if (data != null)
				ProcessIncoming(data);

			return true;
		}

		public bool ClearInterfaceData(List<int> changeIDs)
		{
			changeTrackerService.SetReceived(changeIDs);
			return true;
		}

		public List<PosPictureDto> GetMissingPictures(List<PosPictureDto> pictures)
		{
			//this method is not used with TAF, as they update all pictures via the website
			//but pos may still to send us pictures, so leave method here
			logger.Information("POS sent GetMissing Picures!!! Request Ignored...");
			return null;
		}

		void ProcessIncoming(PosDto data)
		{
			if (data.Customers != null && data.Customers.Count > 0)
				ProcessCustomers(data.Customers);

			if (data.Products != null && data.Products.Count > 0)
				ProcessProducts(data.Products);

			if (data.Orders != null && data.Orders.Count > 0)
				ProcessOrderUpdates(data.Orders);
		}

		void ProcessProducts(List<PosProductDto> productsDto)
		{
			try
			{
				foreach (var productDto in productsDto)
				{
					#region Product

					PosProductVariantDto productVariantDto = productDto.Variants.Single();
					Product product = productService.GetProductBySku(productVariantDto.SKU);

					if (productDto.Deleted)
					{
						if (product != null)
						{
							product.Published = false;
							product.ShowOnHomePage = false;
							productService.UpdateProduct(product);
							logger.Information("Delete product received SKU: {0} {1} - Just Unpublish.", productVariantDto.SKU, product.ShortDescription);
						}
						continue;
					}

					if (product != null)
					{
						product.Price = productVariantDto.Price ?? 0;
						product.OldPrice = productVariantDto.OldPrice ?? 0;
						product.UpdatedOnUtc = DateTime.UtcNow;
						productService.UpdateProduct(product);
						logger.Information("Update product {0} - {1}", product.Sku, product.Name);
					}
					else
					{
						product = new Product
						{
							Name = productDto.Group1Description + " " + productDto.Name,
							ShortDescription = productDto.ShortDescription,
							FullDescription = productDto.FullDescription.Replace("\n", "<br/>"),
							Sku = productVariantDto.SKU,
							Price = productVariantDto.Price ?? 0,
							OldPrice = productVariantDto.OldPrice ?? 0,
							CreatedOnUtc = DateTime.UtcNow,
							UpdatedOnUtc = DateTime.UtcNow,
							ManageInventoryMethod = ManageInventoryMethod.DontManageStock,
							Published = false,
							ProductType = ProductType.SimpleProduct,
							IsShipEnabled = true,
							VisibleIndividually = true,
							OrderMinimumQuantity = 1,
							OrderMaximumQuantity = 10000,
							IsFreeShipping = true,
							ProductTemplateId = 2
						};
						productService.InsertProduct(product);
						logger.Information("Created new product {0} - {1}", product.Sku, product.Name);

						#region Category
						Category newCategory = categoryService.GetCategoryById(settings.NewCategoryId);

						categoryService.InsertProductCategory(new ProductCategory
						{
							Category = newCategory,
							Product = product,
						});

						var potentials = new List<Tuple<string, string>>();

						potentials.Add(new Tuple<string, string>("Department", productDto.DepartmentId));
						potentials.Add(new Tuple<string, string>("Class", productDto.ClassId));
						potentials.Add(new Tuple<string, string>("SubClass", productDto.SubClass));
						potentials.Add(new Tuple<string, string>("Group1", productDto.Group1));
						potentials.Add(new Tuple<string, string>("Group2", productDto.Group2));

						string seNameSuffix = string.Empty;
						foreach (var potential in potentials)
						{
							var mappings = posMappingService.GetMappingsByTypeAndKey(potential.Item1, potential.Item2);
							foreach (var mapping in mappings)
							{
								if (mapping.ToType == "Category")
								{
									Category category = categoryService.GetCategoryById(mapping.ToId);

									if (mapping.IncludeInSeName)
										seNameSuffix = category.Name;

									if (category == null)
									{
										logger.Error("PosMapping failed to map category from " + mapping.FromKey + " to " + mapping.ToId.ToString());
										continue;
									}
									if (categoryService.GetProductCategoriesByProductId(product.Id).Any(pc => pc.Category == category))
										continue; //product already in this category

									category.Published = true;
									category.CategoryTemplateId = 1;
									category.AllowCustomersToSelectPageSize = true;
									category.PageSizeOptions = catalogSettings.DefaultCategoryPageSizeOptions;
									category.PageSize = 12;
									category.IncludeInTopMenu = true;

									categoryService.InsertProductCategory(new ProductCategory
									{
										Category = category,
										Product = product,
									});
									logger.Information("PosMapping: Placed " + product.Name + " into " + category.Name);
								}
								else if (mapping.ToType == "AttributeOption")
								{
									var attrOption = specificationAttributeService.GetSpecificationAttributeOptionById(mapping.ToId);

									if (mapping.IncludeInSeName)
										seNameSuffix = attrOption.Name;

									if (attrOption == null)
									{
										logger.Error("PosMapping failed to map attr from " + mapping.FromKey + " to " + mapping.ToId.ToString());
										continue;
									}

									if (specificationAttributeService.GetProductSpecificationAttributes(product.Id).Any(pc => pc.SpecificationAttributeOption == attrOption))
										continue; //product already has this attr

									specificationAttributeService.InsertProductSpecificationAttribute(new ProductSpecificationAttribute
									{
										Product = product,
										SpecificationAttributeOption = attrOption,
										ShowOnProductPage = true,
										AllowFiltering = mapping.AllowFiltering,
									});
									logger.Information("PosMapping: Assigned " + product.Name + " to attribute " + attrOption.Name);
								}
							}
						}
						//create search engine friendly name
						string seName = product.Name;

						if (seNameSuffix != null)
							seName = seName + " " + seNameSuffix;

						seName = product.ValidateSeName(null, seName, true);
						urlRecordService.SaveSlug(product, seName, 0);
						#endregion
					}
					#endregion

					#region Sizes
//WDV036
//					if (productVariantDto.Attributes.Count == 1)
//					{
						ProductAttribute sizeAttribute = productAttributeService.GetProductAttributeById(settings.SizeAttributeId);

						ProductAttributeParser productAttributeParser = new ProductAttributeParser(productAttributeService);

						ProductAttributeMapping productSizeAttribute = product
							.ProductAttributeMappings
							.Where(p => p.ProductAttribute == sizeAttribute)
							.SingleOrDefault();

						if (productSizeAttribute == null)
						{
							productSizeAttribute = new ProductAttributeMapping
							{
								ProductAttribute = sizeAttribute,
								IsRequired = true,
								AttributeControlType = AttributeControlType.DropdownList,
								ProductId = product.Id
							};
							productAttributeService.InsertProductAttributeMapping(productSizeAttribute);
							logger.Error("Added Size Attribute Record to SKU : {0}", product.Sku);
						}

						//Update Product Variant Sizes
						string updList = "", insList = "";
						List<ProductAttributeValue> pvList = productSizeAttribute.ProductAttributeValues.ToList();
						foreach (PosSizeStockQuantityDto sizeAttr in productVariantDto.SizeColStockQuantities)
						{
							if (sizeAttr.SizeId == 0)
								continue;

							ProductAttributeValue pv = pvList.Find(i => i.Name.Trim() == sizeAttr.SizeColName.Trim());
							bool donotShow = posSizeRangeService.RangeSize(productDto.DepartmentId, sizeAttr.SizeColName) > 0;

							if (pv == null)
							{
								//Insert new Size Attribute
								var pSize = new ProductAttributeValue
								{
									ProductAttributeMappingId = productSizeAttribute.Id,
									Name = sizeAttr.SizeColName.Trim(),
									AttributeInterfaceID = sizeAttr.SizeId,
									DisplayOrder = sizeAttr.DisplayOrder,
									noShow = donotShow
								};
								productAttributeService.InsertProductAttributeValue(pSize);
								insList += (insList.Length > 0 ? ", " : "") + (donotShow ? "*" : "") + sizeAttr.SizeColName;
							}
							else
							{
								pv.Name = sizeAttr.SizeColName.Trim();
								pv.AttributeInterfaceID = sizeAttr.SizeId;
								if (pv.noShow.HasValue)
									pv.noShow = donotShow;
								productAttributeService.UpdateProductAttributeValue(pv);
								updList += (updList.Length > 0 ? ", " : "") + (donotShow ? "*" : "") + sizeAttr.SizeColName;
							}
						}
						logger.Information(String.Format("SKU {0} Updated: ({1}) : Inserted: ({2})", product.Sku, updList, insList));
					}
					#endregion
//				}

			}
			catch (Exception ex)
			{
				var err = String.Format("Fatal Error {0} Stack Trace: {1}", ex.Message, ex.StackTrace);
				logger.Fatal(err);
				throw new ApplicationException(err);
			}
		}

		void ProcessOrderUpdates(List<PosOrderStatusChange> ordersDto)
		{
			foreach (PosOrderStatusChange orderDto in ordersDto)
			{
				Order order = orderService.GetOrderById(orderDto.OrderId);

				if (orderDto.OrderStatus == 30)
				{
					var shipment = order.CreateSingleShipment();
					shipmentService.InsertShipment(shipment);
					orderProcessingService.Ship(shipment, true);
				}
				else if (orderDto.OrderStatus == 40)
					orderProcessingService.CancelOrder(order, true);
				else
					logger.Error("Unknown pos order status for order {0} - {1}", orderDto.OrderId, orderDto.OrderStatus);
			}
		}

		void ProcessCustomers(List<PosCustomerDto> customersDto)
		{
			foreach (PosCustomerDto customerDto in customersDto)
			{
				Customer customer = customerService.GetCustomeByPosID(customerDto.CustNo);
				if (customer == null)
				{
					customer = customerService.GetCustomerByEmail(customerDto.Email);
					if (customer == null)
					{
						logger.Error("POS sent us a customer not in db: id {0}, email {1}", customerDto.CustNo, customerDto.Email);
						continue;
					}
					if (customer.Deleted)
					{
						logger.Error("POS sent us a customer marked as deleted: id {0}, email {1}", customerDto.CustNo, customerDto.Email);
						continue;
					}
					customer.PosId = customerDto.CustNo;
				}

				if (customerDto.Deleted != null && customerDto.Deleted.Trim() == "1")
				{
					customer.Active = false; //WDV029
				}
				else
				{ 
					genericAttributeService.SaveAttribute(customer, SystemCustomerAttributeNames.FirstName, customerDto.FirstName);
					genericAttributeService.SaveAttribute(customer, SystemCustomerAttributeNames.LastName, customerDto.LastName);
					genericAttributeService.SaveAttribute(customer, SystemCustomerAttributeNames.StreetAddress, customerDto.StreetAddress);
					genericAttributeService.SaveAttribute(customer, SystemCustomerAttributeNames.StreetAddress2, customerDto.StreetAddress2);
					genericAttributeService.SaveAttribute(customer, SystemCustomerAttributeNames.City, customerDto.City);
					genericAttributeService.SaveAttribute(customer, SystemCustomerAttributeNames.ZipPostalCode, customerDto.ZipPostalCode);
					genericAttributeService.SaveAttribute(customer, SystemCustomerAttributeNames.Phone, customerDto.PhoneNumber);
					genericAttributeService.SaveAttribute(customer, SystemCustomerAttributeNames.Fax, customerDto.FaxNumber);
					genericAttributeService.SaveAttribute(customer, SystemCustomerAttributeNames.MobileNo, customerDto.MobileNumber);
					customer.CardNumber = customerDto.CardNumber;
				}
				customerService.UpdateCustomer(customer);

				//get rid of any changes for this customer waiting to go to pos
				changeTrackerService.DiscardCustomerChange(customer);
			}
		}

		WebDto PrepareOutgoing()
		{
			var data = new WebDto();
			data.Customers = PrepareCustomers();
			data.Orders = PrepareOrders();
			return data;
		}

		List<WebCustomerDto> PrepareCustomers()
		{
			var changedCustomers = changeTrackerService.GetCustomerChanges();
			var customersDto = new List<WebCustomerDto>();

			foreach (TrackedChange change in changedCustomers)
			{
				Customer customer = customerService.GetCustomerById(change.CustomerId.Value);
				if (customer == null)
				{
					changeTrackerService.DiscardTrackedChange(change); //delete the change record
					logger.Warning("There is a change for a customer which does not exist {0}", change.CustomerId);
					continue;
				}

				customersDto.Add(new WebCustomerDto
				{
					EmailOrCustNo = customer.PosId ?? customer.Email,
					Email = customer.Email,
					FirstName = customer.GetAttribute<string>(SystemCustomerAttributeNames.FirstName),
					LastName = customer.GetAttribute<string>(SystemCustomerAttributeNames.LastName),
					StreetAddress = customer.GetAttribute<string>(SystemCustomerAttributeNames.StreetAddress),
					StreetAddress2 = customer.GetAttribute<string>(SystemCustomerAttributeNames.StreetAddress2),
					City = customer.GetAttribute<string>(SystemCustomerAttributeNames.City),
					ZipPostalCode = customer.GetAttribute<string>(SystemCustomerAttributeNames.ZipPostalCode),
					PhoneNumber = customer.GetAttribute<string>(SystemCustomerAttributeNames.Phone),
					ChangeId = change.Id,
				});
			}
			return customersDto;
		}

		List<WebOrderDto> PrepareOrders()
		{
			ProductAttribute sizeAttribute = productAttributeService.GetProductAttributeById(settings.SizeAttributeId);
			ProductAttributeParser productAttributeParser = new ProductAttributeParser(productAttributeService);
			CheckoutAttributeParser checkoutAttributeParser = new CheckoutAttributeParser(checkoutAttributeService);

			var ordersDto = new List<WebOrderDto>();
			var changedOrders = changeTrackerService.GetOrderChanges();

			foreach (TrackedChange change in changedOrders)
			{
				var order = orderService.GetOrderById(change.OrderId.Value);

				try
				{
					if (order == null)
					{
						changeTrackerService.DiscardTrackedChange(change); //delete the change record
						logger.Warning("There is a change for an order which does not exist {0}", change.OrderId);
						continue;
					}
					logger.Information("PosInterface->PrepareOrders(): Processing Order:{0}", order.Id);//WDV039-End

					var orderDto = new WebOrderDto
					{
						OrderDate = DateTime.Now,
						OrderId = order.Id,
						EmailOrCustNo = order.Customer.PosId ?? order.Customer.Email,
						CustomerEmail = order.Customer.Email,
						OrderTotal = order.OrderTotal,
						OrderTax = order.OrderTax,
						OrderShippingInclTax = order.OrderShippingInclTax,
						OrderShippingExclTax = order.OrderShippingExclTax,
						CustomerCurrencyCode = order.CustomerCurrencyCode,
						OrderStatusId = (int)order.OrderStatus,
						PaymentStatusId = (int)order.PaymentStatus,
						ShippingFirstName = (order.ShippingAddress ?? order.Customer.Addresses.First()).FirstName,
						ShippingLastName = (order.ShippingAddress ?? order.Customer.Addresses.First()).LastName,
						ShippingEmail = (order.ShippingAddress ?? order.Customer.Addresses.First()).Email,
						ShippingPhoneNumber = (order.ShippingAddress ?? order.Customer.Addresses.First()).PhoneNumber,
						ShippingFaxNumber = (order.ShippingAddress ?? order.Customer.Addresses.First()).FaxNumber,
						ShippingCompany = (order.ShippingAddress ?? order.Customer.Addresses.First()).Company,
						ShippingAddress1 = (order.ShippingAddress ?? order.Customer.Addresses.First()).Address1,
						ShippingAddress2 = (order.ShippingAddress ?? order.Customer.Addresses.First()).Address2,
						ShippingCity = (order.ShippingAddress ?? order.Customer.Addresses.First()).City,
						ShippingZipPostalCode = (order.ShippingAddress ?? order.Customer.Addresses.First()).ZipPostalCode,
						ShippingStateProvince = (order.ShippingAddress ?? order.Customer.Addresses.First()).StateProvince != null ? (order.ShippingAddress ?? order.Customer.Addresses.First()).StateProvince.Name : null,
						ShippingCountry = (order.ShippingAddress ?? order.Customer.Addresses.First()).Country != null ? (order.ShippingAddress ?? order.Customer.Addresses.First()).Country.Name : null,
						ShippingMethod = order.ShippingMethod,
						PaidDate = DateTime.Now,
						CustomerIP = order.CustomerIp
					};

					bool refunded = order.PaymentStatus == PaymentStatus.PartiallyRefunded || order.PaymentStatus == PaymentStatus.Refunded;
					orderDto.OrderItems = new List<WebOrderItemDto>();
					foreach (var orderProduct in order.OrderItems)
					{
						//WDV033
						int? qty = orderProduct.Quantity;
						if (refunded)
						{
							ReturnRequest returned = orderService.SearchReturnRequests(customerId: order.CustomerId, orderItemId: orderProduct.Id, rs: ReturnRequestStatus.ItemsRefunded)
								.Where(r => r.OrderItemId == orderProduct.Id)
								.FirstOrDefault();

							if (returned == null)
							{
								continue;
							}
							qty = returned.Quantity * -1;
						}

						var orderProductVariantDto = new WebOrderItemDto
						{
							ItemId = orderProduct.Id,
							Name = orderProduct.Product.Name,
							SKU = orderProduct.Product.Sku,
							Quantity = qty,
							UnitPriceExclTax = orderProduct.UnitPriceExclTax,
							UnitPriceInclTax = orderProduct.UnitPriceInclTax,
						};

						var product = orderProduct.Product;
						var productSizeAttribute = product.ProductAttributeMappings
							.Where(a => a.ProductAttribute == sizeAttribute)
							.FirstOrDefault();

						if (productSizeAttribute != null)
						{
							var sizeAttributeValue = productAttributeParser.ParseProductAttributeValues(orderProduct.AttributesXml)
								.Where(v => v.ProductAttributeMapping == productSizeAttribute)
								.FirstOrDefault();

							orderProductVariantDto.SizeChartMapping = sizeAttributeValue.AttributeInterfaceID;
						}
						orderDto.OrderItems.Add(orderProductVariantDto);
					}

					////note that we are only sending the FIRST gift card
					////todo: fix this

					var firstGiftCard = order.GiftCardUsageHistory.FirstOrDefault();

					if (firstGiftCard != null)
					{
						orderDto.GiftVoucherAmount = firstGiftCard.UsedValue;
						orderDto.GiftVoucherNumber = firstGiftCard.GiftCard.GiftCardCouponCode;
						orderDto.GiftVoucherType = settingService.GetSettingByKey<int>("giftvoucherinterfacesettings.vouchertype");
					}

					//WDV039-Start
					int mediaId = 0; 
					if (order.PaymentMethodSystemName != null)
					{
						mediaId = settingService.GetSettingByKey<int>(order.PaymentMethodSystemName.ToLower().Replace("payments.", "") + "paymentsettings.mediaid");//WDV032
					}
					//WDV039-End
					orderDto.Payments = new List<WebOrderPaymentDto>();
					orderDto.Payments.Add(new WebOrderPaymentDto
					{
						PosMediaId = mediaId, //WDV032
						Amount = (order.RefundedAmount > 0) ? (order.RefundedAmount * -1) : order.OrderTotal //WDV033
					});
					orderDto.ChangeId = change.Id;
					ordersDto.Add(orderDto);
				}
				catch (Exception ex)
				{
					logger.Error("Exception on Order:{0}, Message:{1}, Trace:{2}", order.Id, ex.Message, ex.StackTrace); //WDV039
				}
			}
			return ordersDto;
		}
	}
}
