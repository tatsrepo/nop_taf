using System.Collections.Generic;
using Nop.Core.Domain.Topics;

namespace Nop.Services.Topics
{
    public partial interface ITopicSectionsService
    {
        IList<TopicSections> GetAllTopicSections();
		IList<TopicSections> GetTopicSectionsByGroup(int groupId);
		TopicSections GetTopicSectionsById(int topicSectionsId);
		void InsertTopicSections(TopicSections topicSections);
		void UpdateTopicSections(TopicSections topicSections);
		void DeleteTopicSections(TopicSections topicSections);
    }
}
