using FluentValidation;
using Nop.Admin.Models.Templates;
using Nop.Services.Localization;
using Nop.Web.Framework.Validators;

namespace Nop.Admin.Validators.Templates
{
    public class TopicSectionValidator : BaseNopValidator<TopicSectionModel>
    {
		public TopicSectionValidator(ILocalizationService localizationService)
        {
            RuleFor(x => x.Title).NotEmpty().WithMessage(localizationService.GetResource("Admin.System.Templates.Topic.Section.Title.Required"));
        }
    }
}