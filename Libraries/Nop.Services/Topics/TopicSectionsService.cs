using System;
using System.Collections.Generic;
using System.Linq;
using Nop.Core.Data;
using Nop.Core.Domain.Topics;
using Nop.Services.Events;

namespace Nop.Services.Topics
{
    public partial class TopicSectionsService : ITopicSectionsService
    {
        #region Fields

        private readonly IRepository<TopicSections> _topicSectionsRepository;
        private readonly IEventPublisher _eventPublisher;

        #endregion
        
        #region Ctor

        public TopicSectionsService(IRepository<TopicSections> topicSectionsRepository, IEventPublisher eventPublisher)
        {
            this._topicSectionsRepository = topicSectionsRepository;
            this._eventPublisher = eventPublisher;
        }

        #endregion

        #region Methods

		public virtual void DeleteTopicSections(TopicSections topicSections)
        {
			if (topicSections == null)
				throw new ArgumentNullException("topicSections");

			_topicSectionsRepository.Delete(topicSections);

            //event notification
			_eventPublisher.EntityDeleted(topicSections);
        }

		public virtual IList<TopicSections> GetAllTopicSections()
        {
            return (from pt in _topicSectionsRepository.Table
				orderby pt.Grouping, pt.DisplayOrder
				select pt).ToList();
        }

		public virtual IList<TopicSections> GetTopicSectionsByGroup(int groupId)
		{
			var sect = GetTopicSectionsById(groupId).Grouping;
			return (from pt in _topicSectionsRepository.Table
					where pt.Grouping == sect
					orderby pt.DisplayOrder
					select pt).ToList();
		}

		public virtual TopicSections GetTopicSectionsById(int topicSectionsId)
        {
			if (topicSectionsId == 0)
                return null;

			return _topicSectionsRepository.GetById(topicSectionsId);
        }

        public virtual void InsertTopicSections(TopicSections topicSections)
        {
			if (topicSections == null)
				throw new ArgumentNullException("topicSections");

			_topicSectionsRepository.Insert(topicSections);

            //event notification
			_eventPublisher.EntityInserted(topicSections);
        }

		public virtual void UpdateTopicSections(TopicSections topicSections)
        {
			if (topicSections == null)
				throw new ArgumentNullException("topicSections");

			_topicSectionsRepository.Update(topicSections);

            //event notification
			_eventPublisher.EntityUpdated(topicSections);
        }
        
        #endregion
    }
}
