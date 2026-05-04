using System.Data.Entity.ModelConfiguration;
using Nop.Plugin.Misc.PosInterface.Domain;

namespace Nop.Plugin.Misc.PosInterface.Data
{
	public class TrackedChangeMap : EntityTypeConfiguration<TrackedChange>
	{
		public TrackedChangeMap()
		{
			ToTable("PosTrackedChanges");
			HasKey(m => m.Id);
			Property(m => m.ChangeDate);
			Property(m => m.CustomerId);
			Property(m => m.OrderId);
			Property(m => m.Received);
		}
	}
}
