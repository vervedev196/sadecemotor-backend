using FluentValidation;

namespace Identity.API.Features.CmsManagements.CreateRole
{
    public class CreateRoleRequestValidator : AbstractValidator<CreateRoleRequest>
    {
        public CreateRoleRequestValidator()
        {
            RuleFor(request => request.Name).NotEmpty().MaximumLength(50);
        }
    }
}
