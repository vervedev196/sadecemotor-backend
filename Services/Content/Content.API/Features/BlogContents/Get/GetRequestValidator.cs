using FluentValidation;

namespace Content.API.Features.BlogContents.Get;

public class GetContentRequestValidator : AbstractValidator<GetContentRequest>
{
    public GetContentRequestValidator()
    {
    }
}