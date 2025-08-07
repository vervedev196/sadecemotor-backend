using FluentValidation;

namespace ClassifiedAds.API.Features.ClassifiedAdEdits.GetById;

public class GetClassifiedAdEditByIdRequestValidator : AbstractValidator<GetClassifiedAdEditByIdRequest>
{
    public GetClassifiedAdEditByIdRequestValidator()
    {
        RuleFor(request => request.ClassifiedAdEditId).NotEqual(Guid.Empty);
    }
}