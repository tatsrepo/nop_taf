using Nop.Core;

namespace Nop.Plugin.Misc.PosInterface.Domain
{
	public class CategoryMapping : BaseEntity
	{
		public virtual int CategoryId { get; set; }
		public virtual bool IsSubCategory { get; set; }
		public virtual string PosId { get; set; }
	}
}