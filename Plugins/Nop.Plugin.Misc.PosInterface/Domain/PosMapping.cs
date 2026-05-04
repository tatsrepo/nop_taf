using Nop.Core;

namespace Nop.Plugin.Misc.PosInterface.Domain
{
	public partial class PosMapping : BaseEntity
	{
		public string FromType { get; set; }
		public string FromKey { get; set; }
		public string ToType { get; set; }
		public int ToId { get; set; }
		public bool IncludeInSeName { get; set; }
		public bool AllowFiltering { get; set; }
	}
}
