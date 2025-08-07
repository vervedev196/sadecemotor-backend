using FluentValidation;

namespace ClassifiedAds.API.Features.ClassifiedAds.GetPreview;

public class GetPreviewRequestValidator : AbstractValidator<GetPreviewRequest>
{
    public GetPreviewRequestValidator()
    {
        RuleFor(request => request.ClassifiedAdId).NotEqual(Guid.Empty);
    }
}