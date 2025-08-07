using FluentValidation;

namespace Social.API.Features.Friendships.GetProfileById;

public class GetProfileByIdRequestValidator : AbstractValidator<GetProfileByIdRequest>
{
    public GetProfileByIdRequestValidator()
    {
        RuleFor(request => request.ProfileId).NotEqual(Guid.Empty);
    }
}