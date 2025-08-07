using FluentValidation;

namespace Social.API.Features.Communities.Complain;

public class ComplainCommunityRequestValidator : AbstractValidator<ComplainCommunityRequest>
{
    public ComplainCommunityRequestValidator()
    {
        RuleFor(request => request.AccountId).NotEqual(Guid.Empty);
        RuleFor(request => request.CommunityId).NotEqual(Guid.Empty);
        RuleFor(request => request.Reason).NotEmpty();
    }
}