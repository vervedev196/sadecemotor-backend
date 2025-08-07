using FluentValidation;

namespace ClassifiedAds.API.Features.ClassifiedAds.Delete;

public class DeleteClassifiedAdRequestValidator : AbstractValidator<DeleteClassifiedAdRequest>
{
    public DeleteClassifiedAdRequestValidator()
    {
        RuleFor(request => request.Id).NotEqual(Guid.Empty);
    }
}