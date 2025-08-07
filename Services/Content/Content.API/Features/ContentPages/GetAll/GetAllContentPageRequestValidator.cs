using FluentValidation;

namespace Content.API.Features.ContentPages.GetAll;

public class GetAllContentPageRequestValidator : AbstractValidator<GetAllContentPageRequest>
{
    public GetAllContentPageRequestValidator()
    {
        RuleFor(request => request.PageIndex).GreaterThanOrEqualTo(1);
        RuleFor(request => request.PageSize).GreaterThanOrEqualTo(1).LessThanOrEqualTo(100);
    }
}