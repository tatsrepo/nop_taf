using System.Collections.Generic;
using System.Web.Mvc;
using Nop.Web.Framework.Mvc;

namespace Nop.Web.Models.Customer
{
	public partial class RegisterModel : BaseNopModel
	{
		public IList<SelectListItem> AvailableTitles { get; set; }
		public IList<SelectListItem> AvailableStores { get; set; }

		public int? StorId { get; set; }
		public int? AltStorId { get; set; }

		public string MobileNo { get; set; }

	}
}