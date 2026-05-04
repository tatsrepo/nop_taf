using Nop.Core;
using System;

namespace Nop.Plugin.Misc.PosInterface.Domain
{
	public class TrackedChange : BaseEntity
	{
		public virtual DateTime ChangeDate { get; set; }
		public virtual int? OrderId { get; set; }
		public virtual int? CustomerId { get; set; }
		public virtual bool Received { get; set; }
	}
}