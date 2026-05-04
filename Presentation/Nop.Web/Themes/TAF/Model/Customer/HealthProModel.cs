using Nop.Web.Framework.Mvc;

namespace Nop.Web.Models.Customer
{
	public partial class HealthProModel : BaseNopModel
	{
		public string CustomerId { get; set; }
		public string Name { get; set; }
		public string Address { get; set; }
		public string EMail { get; set; }
		public string Phone { get; set; }
		public bool ClubFitMember { get; set; }
		public string BGInformation { get; set; }
		public int RecommendedShoe { get; set; }
		public string Shoe1 { get; set; }
		public string Shoe2 { get; set; }
		public string Shoe3 { get; set; }
		public string Shoe4 { get; set; }
	}
}