using System.Text.RegularExpressions;
using FluentValidation;

namespace ClassifiedAds.API.Features.ClassifiedAds.UpdateById;

public class UpdateClassifiedAdByIdRequestValidator : AbstractValidator<UpdateClassifiedAdByIdRequest>
{
    public UpdateClassifiedAdByIdRequestValidator()
    {
        RuleFor(request => request.Id).NotEqual(Guid.Empty);
        RuleFor(request => request.BrandId)
            .NotEqual(Guid.Empty)
            .When(request => request.BrandId.HasValue);

        RuleFor(request => request.ModelId)
            .NotEqual(Guid.Empty)
            .When(request => request.ModelId.HasValue);

        RuleFor(request => request.CategoryId).NotEqual(Guid.Empty);
        RuleFor(request => request.CityId).NotEqual(Guid.Empty);
        RuleFor(request => request.TownId).NotEqual(Guid.Empty);
        RuleFor(request => request.CommunicationPreference).IsInEnum();
        RuleFor(request => StripHtml(request.Description)).MaximumLength(5000).When(request => request.Description != null);
    }

    private static string? StripHtml(string? input)
    {
        return input == null ? null : Regex.Replace(input, "<.*?>", String.Empty);
    }
}