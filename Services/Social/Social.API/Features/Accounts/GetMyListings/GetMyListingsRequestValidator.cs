using FluentValidation;

namespace Social.API.Features.Accounts.GetMyListings;

public class GetMyListingsRequestValidator : AbstractValidator<GetMyListingsRequest>
{
    public GetMyListingsRequestValidator()
    {
        RuleFor(request => request.AccountId).NotEqual(Guid.Empty);
    }
}