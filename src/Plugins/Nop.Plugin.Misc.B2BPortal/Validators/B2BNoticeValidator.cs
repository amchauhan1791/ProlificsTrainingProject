using FluentValidation;
using Nop.Plugin.Misc.B2BPortal.Domain;
using Nop.Plugin.Misc.B2BPortal.Models.B2BNotice;
using Nop.Services.Localization;
using Nop.Web.Framework.Validators;

namespace Nop.Plugin.Misc.B2BPortal.Validators;
public class B2BNoticeValidator : BaseNopValidator<B2BNoticeModel>
{
    public B2BNoticeValidator(ILocalizationService localizationService)
    {
        RuleFor(x => x.Title).NotEmpty().WithMessageAwait(localizationService.GetResourceAsync("Plugins.Misc.B2BPortal.Notices.Fields.Title.Required"));

        SetDatabaseValidationRules<B2BNotice>();

    }
}
