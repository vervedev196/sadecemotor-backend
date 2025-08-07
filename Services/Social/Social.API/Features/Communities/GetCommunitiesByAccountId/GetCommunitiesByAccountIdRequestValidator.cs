using FluentValidation;

namespace Social.API.Features.Communities.GetCommunitiesByAccountId;

public class GetCommunitiesByAccountIdRequestValidator : AbstractValidator<GetCommunitiesByAccountIdRequest>
{
    public GetCommunitiesByAccountIdRequestValidator()
    {
        RuleFor(request => request.RequestedAccountId).NotEqual(Guid.Empty);
    }
}