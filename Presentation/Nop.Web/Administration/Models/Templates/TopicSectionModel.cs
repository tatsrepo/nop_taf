using System.Web.Mvc;
using FluentValidation.Attributes;
using Nop.Admin.Validators.Templates;
using Nop.Web.Framework;
using Nop.Web.Framework.Mvc;

namespace Nop.Admin.Models.Templates
{
    [Validator(typeof(TopicSectionValidator))]
    public partial class TopicSectionModel : BaseNopEntityModel
    {
        [NopResourceDisplayName("Admin.System.Templates.Topic.Section.Title")]
        [AllowHtml]
        public string Title { get; set; }

		[NopResourceDisplayName("Admin.System.Templates.Topic.Section.Active")]
        [AllowHtml]
        public bool Active { get; set; }

		[NopResourceDisplayName("Admin.System.Templates.Topic.Section.DisplayOrder")]
        public int DisplayOrder { get; set; }

		[NopResourceDisplayName("Admin.System.Templates.Topic.Section.Grouping")]
		public int Grouping { get; set; }
	}
}