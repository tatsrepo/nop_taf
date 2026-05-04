using System.ComponentModel.DataAnnotations;
using Nop.Web.Framework.Mvc;
using System.ComponentModel;

namespace Nop.Web.Models.Customer
{
	public class ClubFitModel : BaseNopModel
	{
		[DisplayName("ClubFit Number")]
		[Required]
		public string CardNumber { get; set; }

		[Required]
		public string LastName { get; set; }
	}
}