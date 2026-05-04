using System.Data.Entity.ModelConfiguration;
using Nop.Plugin.Misc.PosInterface.Domain;

namespace Nop.Plugin.Misc.PosInterface.Data
{
	public partial class PosMappingMap : EntityTypeConfiguration<PosMapping>
	{
		public PosMappingMap()
		{
			this.ToTable("PosMappings");
			this.HasKey(c => c.Id);

			this.Property(u => u.FromType).IsRequired();
			this.Property(u => u.ToType).IsRequired();

			this.Property(u => u.FromKey).IsRequired();
			this.Property(u => u.ToId).IsRequired();
		}
	}
}
