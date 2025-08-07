using FluentValidation;

namespace Content.API.Features.BlogContents.SetEmojiPoint;

public class SetEmojiPointRequestValidator : AbstractValidator<SetEmojiPointRequest>
{
    public SetEmojiPointRequestValidator()
    {
        RuleFor(x => x.BlogContentId).NotEmpty();
        RuleFor(x => x.ReactionType).IsInEnum();
    }
}