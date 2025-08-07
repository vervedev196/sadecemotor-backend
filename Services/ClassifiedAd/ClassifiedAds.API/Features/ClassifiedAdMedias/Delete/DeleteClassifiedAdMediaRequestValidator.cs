using FluentValidation;

namespace ClassifiedAds.API.Features.ClassifiedAdMedias.Delete;

public class DeleteClassifiedAdMediaRequestValidator : AbstractValidator<DeleteClassifiedAdMediaRequest>
{
    public DeleteClassifiedAdMediaRequestValidator()
    {
        RuleFor(request => request.Id).NotEqual(Guid.Empty);
    }
}