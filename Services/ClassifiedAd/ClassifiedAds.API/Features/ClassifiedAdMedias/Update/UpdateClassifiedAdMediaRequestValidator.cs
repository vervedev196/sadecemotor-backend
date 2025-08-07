using ClassifiedAds.Data.Relational.Enums;
using FluentValidation;

namespace ClassifiedAds.API.Features.ClassifiedAdMedias.Update;

public class UpdateClassifiedAdMediaRequestValidator : AbstractValidator<UpdateClassifiedAdMediaRequest>
{
    public UpdateClassifiedAdMediaRequestValidator()
    {
        RuleFor(request => request.ClassifiedAdMediaId).NotEmpty();
        RuleFor(request => request.Order).GreaterThan(0);
        RuleFor(request => request.MediaType).IsInEnum();
        RuleFor(request => request.IsCover).Equal(false).When(
            w => w.MediaType is ClassifiedAdMediaType.EngineVideo or ClassifiedAdMediaType.Video,
            ApplyConditionTo.CurrentValidator);
    }
}