using Nop.Core.Domain.Topics;

namespace Nop.Data.Mapping.Topics
{
    public partial class TopicSectionsMap : NopEntityTypeConfiguration<TopicSections>
    {
        public TopicSectionsMap()
        {
            this.ToTable("TopicSections");
            this.HasKey(t => t.Id);
        }
    }
}