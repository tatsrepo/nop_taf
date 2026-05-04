using System.Collections.Generic;
using System.ComponentModel;

namespace Nop.Plugin.Misc.PosInterface.Models
{
	public class SettingsModel
	{
		[DisplayName("User Name")]
		public string Username { get; set; }

		[DisplayName("Password")]
		public string Password { get; set; }

		public List<PosMappingModel> Items { get; set; }

		//WDV014
		public List<PosSizeRangeModel> SizeRange { get; set; }

		[DisplayName("Size Attribute Id")]
		public int SizeAttributeId { get; set; }

		[DisplayName("Task Id")]
		public int TaskIdId { get; set; }

		[DisplayName("New Category Id")]
		public int NewCategoryId { get; set; }

		[DisplayName("Purge After")]
		public int PurgeAfter { get; set; }

		[DisplayName("Size Update")]
		public bool SizeUpd { get; set; }

		[DisplayName("Mens Category Id")]
		public int MensCategoryId { get; set; }

		[DisplayName("Mens Recently Added Category Id")]
		public int MensRecentlyAddedCategoryId { get; set; }

		[DisplayName("Mens On Sale Category Id")]
		public int MensOnSaleCategoryId { get; set; }

		[DisplayName("Womens Category Id")]
		public int WomensCategoryId { get; set; }

		[DisplayName("Womens Recently Added Category Id")]
		public int WomensRecentlyAddedCategoryId { get; set; }

		[DisplayName("Womens On Sale Category Id")]
		public int WomensOnSaleCategoryId { get; set; }
	}
}
