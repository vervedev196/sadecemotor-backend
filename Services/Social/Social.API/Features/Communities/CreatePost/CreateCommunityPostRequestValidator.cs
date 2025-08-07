using FluentValidation;

namespace Social.API.Features.Communities.CreatePost;

public class CreateCommunityPostRequestValidator : AbstractValidator<CreateCommunityPostRequest>
{
    public CreateCommunityPostRequestValidator()
    {
        RuleFor(request => request.AccountId).NotEqual(Guid.Empty);
        RuleFor(request => request.CommunityId).NotEqual(Guid.Empty);
        RuleFor(request => request.Content).NotEmpty().MaximumLength(340);
        When(request => request.Listing != null, () =>
        {
            RuleFor(request => request.Listing.Id).NotNull();
            RuleFor(request => request.Listing.Id).NotEqual(Guid.Empty);
        });
    }
}