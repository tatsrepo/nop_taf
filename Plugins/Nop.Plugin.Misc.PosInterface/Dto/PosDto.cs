using System.Collections.Generic;
using System.Xml.Serialization;
using System;

namespace Nop.Plugin.Misc.PosInterface.Dto
{

	public class PosDto
	{
		[XmlArrayItem(ElementName = "ProductInterface")]
		public List<PosProductDto> Products { get; set; }

		[XmlArrayItem(ElementName = "OrderInterface")]
		public List<PosOrderStatusChange> Orders { get; set; }

		[XmlArray(ElementName = "ProductVariantQuantities")]
		[XmlArrayItem(ElementName = "ProductVariantQuantityInterface")]
		public List<PosProductVariantDto> NonSizeColStockQuantities { get; set; }

		[XmlArray(ElementName = "ProductAttributeQuantities")]
		[XmlArrayItem(ElementName = "ProductVariantAttributeValueInterface")]
		public List<PosSizeStockQuantityDto> SizeColStockQuantities { get; set; }

		[XmlArrayItem(ElementName = "PictureInterface")]
		public List<PosPictureDto> Pictures { get; set; }

		[XmlArrayItem(ElementName = "CustomerInterface")]
		public List<PosCustomerDto> Customers { get; set; }
	}

	[XmlType(TypeName = "PictureInterface")]
	public class PosPictureDto
	{
		[XmlElement(ElementName = "PictureHash")]
		public string PosHash { get; set; }

		[XmlElement(ElementName = "PictureData")]
		public string DataBase64 { get; set; }

		[XmlElement(ElementName = "PictureEncoding")]
		public string Encoding { get; set; }
	}

	public class PosOrderStatusChange
	{
		public int OrderId { get; set; }

		[XmlElement(ElementName = "OrderStatusId")]
		public int OrderStatus { get; set; }

		[XmlElement(ElementName = "Username")]
		public string CustomerNumber { get; set; }
	}

	public class PosProductDto
	{
		[XmlElement(ElementName = "Department")]
		public string DepartmentId { get; set; }

		[XmlElement(ElementName = "DepartmentDescription")]
		public string DepartmentName { get; set; }

		[XmlElement(ElementName = "DeptClass")]
		public string ClassId { get; set; }

		[XmlElement(ElementName = "DeptClassDescription")]
		public string ClassName { get; set; }

		[XmlElement(ElementName = "SubClass")]
		public string SubClass { get; set; }

		[XmlElement(ElementName = "SubClassDescription")]
		public string SubClassDescription { get; set; }

		[XmlElement(ElementName = "Group1")]
		public string Group1 { get; set; } //brand

		[XmlElement(ElementName = "Group1Description")]
		public string Group1Description { get; set; }

		[XmlElement(ElementName = "Group2")]
		public string Group2 { get; set; } //Arch type

		[XmlElement(ElementName = "Group2Description")]
		public string Group2Description { get; set; }

		[XmlElement(ElementName = "Vendors")]
		public string VendorStr { get; set; }

		[XmlElement(ElementName = "Name")]
		public string Name { get; set; }

		[XmlElement(ElementName = "ShortDescription")]
		public string ShortDescription { get; set; }

		[XmlElement(ElementName = "FullDescription")]
		public string FullDescription { get; set; }

		[XmlArray(ElementName = "ProductPictureHashes")]
		public List<string> PictureHashes { get; set; }

		[XmlArray(ElementName = "ProductVariants")]
		[XmlArrayItem(ElementName = "ProductVariantInterface")]
		public List<PosProductVariantDto> Variants { get; set; }

		[XmlElement(ElementName = "Deleted")]
		public bool Deleted { get; set; }
	}

	public class PosProductVariantDto
	{
		public string Name { get; set; }
		public string SKU { get; set; }
		public string Description { get; set; }
		public int? StockQuantity { get; set; }
		public decimal? Price { get; set; }
		public decimal? OldPrice { get; set; }

		[XmlArray(ElementName = "ProductAttributes")]
		[XmlArrayItem(ElementName = "ProductVariantAttributeInterface")]
		public List<PosProductVariantAttributeDto> Attributes { get; set; }

		[XmlArray(ElementName = "ProductAttributeValues")]
		[XmlArrayItem(ElementName = "ProductVariantAttributeValueInterface")]
		public List<PosSizeStockQuantityDto> SizeColStockQuantities { get; set; }
	}

	public class PosSizeStockQuantityDto
	{
		public string SKU { get; set; }
		public int StockQuantity { get; set; }

		[XmlElement(ElementName = "Name")]
		public string SizeColName { get; set; }

		[XmlElement(ElementName = "AttributeInterfaceId")]
		public int SizeId { get; set; }

		[XmlElement(ElementName = "DisplayOrder")]
		public int DisplayOrder { get; set; }

	}

	public class PosProductVariantAttributeDto
	{ }

	public class PosCustomerDto
	{
		public DateTime? CreatedOn;
		public int? ChangeId;
		public string Email { get; set; }

		[XmlElement(ElementName = "Username")]
		public string CustNo { get; set; }

		public string FirstName { get; set; }
		public string LastName { get; set; }
		public string StreetAddress { get; set; }
		public string StreetAddress2 { get; set; }
		public string City { get; set; }
		public string ZipPostalCode { get; set; }
		public string PhoneNumber { get; set; }

		public string CardNumber { get; set; }
		public double? LoyaltyPoints { get; set; }

		public string MobileNumber { get; set; }		
		public string FaxNumber { get; set; }

		public string Deleted { get; set; }
	}
}