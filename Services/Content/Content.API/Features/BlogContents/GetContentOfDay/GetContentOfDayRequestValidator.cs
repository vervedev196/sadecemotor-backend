using FluentValidation;

namespace Content.API.Features.BlogContents.GetContentOfDay;

public class GetContentOfDayRequestValidator : AbstractValidator<GetContentOfDayRequest>
{
    public GetContentOfDayRequestValidator()
    {
    }
}