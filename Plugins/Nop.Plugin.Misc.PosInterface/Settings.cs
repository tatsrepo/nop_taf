using Nop.Core.Configuration;

namespace Nop.Plugin.Misc.PosInterface
{
	public class PosInterfaceSettings : ISettings
	{
		public string Username { get; set; }
		public string Password { get; set; }
		public int PurgeAfter { get; set; }
		public int SizeAttributeId { get; set; }
		public int TaskId { get; set; }
		public bool SizeUpd { get; set; }
		public int NewCategoryId { get; set; }
		public int MensCategoryId { get; set; }
		public int MensRecentlyAddedCategoryId { get; set; } //10414
		public int MensOnSaleCategoryId { get; set; } //10415
		public int WomensCategoryId { get; set; }
		public int WomensRecentlyAddedCategoryId { get; set; } //10416
		public int WomensOnSaleCategoryId { get; set; } //10417
	}
}