using Nop.Web.Framework.Mvc;

namespace Nop.Web.Models.Topics
{
	public partial class TopicPages : BaseNopEntityModel
	{
		public string Title { get; set; }
		public string MetaTitle { get; set; }
		public bool Selected { get; set; }
	}
}