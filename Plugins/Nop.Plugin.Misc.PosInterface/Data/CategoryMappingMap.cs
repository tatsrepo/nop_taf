using System.Data.Entity.ModelConfiguration;
using Nop.Plugin.Misc.PosInterface.Domain;

namespace Nop.Plugin.Misc.PosInterface.Data
{
	public class CategoryMappingMap : EntityTypeConfiguration<CategoryMapping>
	{
		public CategoryMappingMap()
		{
			ToTable("PosCategoryMappings");
			HasKey(m => m.Id);
			Property(m => m.IsSubCategory);
			Property(m => m.CategoryId);
			Property(m => m.PosId);
		}
	}
}
