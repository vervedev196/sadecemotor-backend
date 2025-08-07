using FluentValidation;

namespace Identity.API.Features.Versions.Update;

public class UpdateAppVersionRequestValidator : AbstractValidator<UpdateAppVersionRequest>
{
    public UpdateAppVersionRequestValidator()
    {
        RuleFor(request => request.Title).NotEmpty();
        RuleFor(request => request.Description).NotEmpty();
        RuleFor(request => request.Android).NotEmpty();
        RuleFor(request => request.Ios).NotEmpty();
    }
}