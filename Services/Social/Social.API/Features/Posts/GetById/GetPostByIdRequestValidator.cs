using FluentValidation;

namespace Social.API.Features.Posts.GetById;

public class GetPostByIdRequestValidator : AbstractValidator<GetPostByIdRequest>
{
    public GetPostByIdRequestValidator()
    {
        RuleFor(request => request.PostId).NotEqual(Guid.Empty);
    }
}