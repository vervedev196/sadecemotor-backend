using FluentValidation;

namespace ClassifiedAds.API.Features.ClassifiedAdEdits.Detail;

public class GetClassifiedAdEditByClassifiedAdIdRequestValidator : AbstractValidator<GetClassifiedAdEditByClassifiedAdIdRequest>
{
    public GetClassifiedAdEditByClassifiedAdIdRequestValidator()
    {
        RuleFor(request => request.ClassifiedAdId).NotEqual(Guid.Empty);
    }
}