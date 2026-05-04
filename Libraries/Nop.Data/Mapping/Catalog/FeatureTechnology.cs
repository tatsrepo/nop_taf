using Nop.Core.Domain.Catalog;

namespace Nop.Data.Mapping.Catalog
{
    public partial class FeatureTechnologyMap : NopEntityTypeConfiguration<FeatureTechnology>
    {
		public FeatureTechnologyMap()
        {
			this.ToTable("Product_Feature_Technology");
            this.HasKey(ft => ft.Id);

			this.Property(m => m.FeatureTech).HasMaxLength(1);

        }
    }
}