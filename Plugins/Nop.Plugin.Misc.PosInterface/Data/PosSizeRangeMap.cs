using System.Data.Entity.ModelConfiguration;
using Nop.Plugin.Misc.PosInterface.Domain;

namespace Nop.Plugin.Misc.PosInterface.Data
{
	public partial class PosSizeRangeMap : EntityTypeConfiguration<PosSizeRange>
	{
		public PosSizeRangeMap()
		{
			this.ToTable("PosSizeRange");
			this.HasKey(c => c.Id);
		}
	}
}
