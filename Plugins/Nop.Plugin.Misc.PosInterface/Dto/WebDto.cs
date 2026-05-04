using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Nop.Plugin.Misc.PosInterface.Dto
{
	public class WebDto
	{
		[XmlArrayItem(ElementName = "OrderInterface")]
		public List<WebOrderDto> Orders { get; set; }

		[XmlArrayItem(ElementName = "CustomerInterface")]
		public List<WebCustomerDto> Customers { get; set; }
	}

	public class WebOrderDto
	{
		[XmlElement(ElementName = "CreatedOn")]
		public DateTime OrderDate { get; set; }

		public int OrderId { get; set; }
		public string CustomerEmail { get; set; }
		public decimal OrderTotal { get; set; }
		public decimal OrderTax { get; set; }
		public decimal OrderShippingInclTax { get; set; }
		public decimal OrderShippingExclTax { get; set; }
		public string CustomerCurrencyCode { get; set; }
		public int OrderStatusId { get; set; }
		public int PaymentStatusId { get; set; }
		public string CustomerIP { get; set; }

		public string ShippingFirstName { get; set; }
		public string ShippingLastName { get; set; }
		public string ShippingEmail { get; set; }
		public string ShippingPhoneNumber { get; set; }
		public string ShippingFaxNumber { get; set; }
		public string ShippingCompany { get; set; }
		public string ShippingAddress1 { get; set; }
		public string ShippingAddress2 { get; set; }
		public string ShippingCity { get; set; }
		public string ShippingStateProvince { get; set; }
		public string ShippingZipPostalCode { get; set; }
		public string ShippingCountry { get; set; }

		public string ShippingMethod { get; set; }
		public DateTime PaidDate { get; set; }

		public DateTime? ShippedDate { get; set; }
		public DateTime? DeliveryDate { get; set; }
		public string TrackingNumber { get; set; }

		[XmlElement(ElementName = "Username")]
		public string EmailOrCustNo { get; set; }

		[XmlArray(ElementName = "OrderProductVariants")]
		[XmlArrayItem(ElementName = "OrderProductVariantInterface")]
		public List<WebOrderItemDto> OrderItems { get; set; }

		[XmlArray(ElementName = "OrderPayments")]
		[XmlArrayItem(ElementName = "OrderPaymentInterface")]
		public List<WebOrderPaymentDto> Payments { get; set; }

		public int ChangeId { get; set; }

		public string Comments { get; set; }

		public decimal GiftVoucherAmount { get; set; }
		public string GiftVoucherNumber { get; set; }
		public int GiftVoucherType { get; set; }
	}

	public class WebOrderPaymentDto
	{
		[XmlElement(ElementName = "MediaID")]
		public int? PosMediaId { get; set; }

		public decimal? Amount { get; set; }

		public string Reference { get; set; }
	}

	public class WebOrderItemDto
	{
		[XmlElement(ElementName = "OrderProductVariantId")]
		public int ItemId { get; set; }

		public decimal? UnitPriceInclTax { get; set; }
		public decimal? UnitPriceExclTax { get; set; }
		public int? Quantity { get; set; }
		public string SKU { get; set; }

		[XmlElement(ElementName = "ProductVariantName")]
		public string Name { get; set; }

		[XmlElement(ElementName = "AttributeInterfaceId")]
		public int? SizeChartMapping { get; set; }
	}

	public class WebCustomerDto
	{
		public int? ChangeId { get; set; }

		[XmlElement(ElementName = "Username")]
		public string EmailOrCustNo { get; set; }

		public string Email { get; set; }
		public string FirstName { get; set; }
		public string LastName { get; set; }
		public string StreetAddress { get; set; }
		public string StreetAddress2 { get; set; }
		public string City { get; set; }
		public string ZipPostalCode { get; set; }
		public string PhoneNumber { get; set; }
	}
}