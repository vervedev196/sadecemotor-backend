using FluentValidation;

namespace Identity.API.Features.CmsManagements.CreateClaims
{
    public class CreateClaimsRequestValidator : AbstractValidator<CreateClaimsRequest>
    {
        public CreateClaimsRequestValidator()
        {
            RuleFor(request => request.Name).NotEmpty().MaximumLength(50);
            RuleFor(request => request.Value).NotEmpty().MaximumLength(50);
            RuleFor(request => request.Description).NotEmpty().MaximumLength(100);
        }
    }
}
