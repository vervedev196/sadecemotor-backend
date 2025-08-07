using FluentValidation;

namespace ClassifiedAds.API.Features.ClassifiedAdMedias.CmsMediaDelete;

public class DeleteCmsClassifiedAdMediaRequestValidator : AbstractValidator<DeleteCmsClassifiedAdMediaRequest>
{
    public DeleteCmsClassifiedAdMediaRequestValidator()
    {
        RuleFor(request => request.Id).NotEqual(Guid.Empty);
    }
}