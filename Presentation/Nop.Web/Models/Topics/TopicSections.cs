using Nop.Web.Framework.Mvc;
using System.Collections.Generic;

namespace Nop.Web.Models.Topics
{
	public partial class TopicSections : BaseNopEntityModel
	{
		public string Title { get; set; }
		public int SectionId { get; set; }
		public IList<TopicPages> Pages { get; set; }
	}
}