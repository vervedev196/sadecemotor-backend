using FluentValidation;

namespace Identity.API.Features.Roles.Assign;

public class AssignRoleRequestValidator : AbstractValidator<AssignRoleRequest>
{
    public AssignRoleRequestValidator()
    {
        RuleFor(request => request.AccountId).NotEqual(Guid.Empty);
        RuleFor(request => request.RoleId).NotEqual(Guid.Empty);
    }
}