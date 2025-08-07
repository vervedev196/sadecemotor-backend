using FluentValidation;

namespace Social.API.Features.Communities.GetById;

public class GetCommunityByIdRequestValidator : AbstractValidator<GetCommunityByIdRequest>
{
    public GetCommunityByIdRequestValidator()
    {
        RuleFor(request => request.CommunityId).NotEqual(Guid.Empty);
    }
}