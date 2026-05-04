namespace Nop.Plugin.Misc.PosInterface.Models
{
	public class PosMappingModel
	{
		public string FromType { get; set; }
		public string FromKey { get; set; }

		public string ToType { get; set; }
		public string ToItem { get; set; }

		public bool IncludeInSeName { get; set; }
		public bool AllowFiltering { get; set; }
	}
}
