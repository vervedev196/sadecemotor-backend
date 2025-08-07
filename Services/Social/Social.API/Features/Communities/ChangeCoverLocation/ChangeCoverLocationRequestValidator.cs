using FluentValidation;

namespace Social.API.Features.Communities.ChangeCoverLocation;

public class ChangeCoverLocationRequestValidator : AbstractValidator<ChangeCoverLocationRequest>
{
    public ChangeCoverLocationRequestValidator()
    {
        RuleFor(request => request.AccountId).NotEqual(Guid.Empty);
        RuleFor(request => request.CommunityId).NotEqual(Guid.Empty);
        RuleFor(request => request.ImagePosition).NotNull();
    }
}