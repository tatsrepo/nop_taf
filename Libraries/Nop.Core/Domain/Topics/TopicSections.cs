namespace Nop.Core.Domain.Topics
{
    public partial class TopicSections : BaseEntity
    {
        public string Title { get; set; }
        public bool Active { get; set; }
        public int DisplayOrder { get; set; }
		public int Grouping{ get; set; } /*WDV000*/
	}
}
