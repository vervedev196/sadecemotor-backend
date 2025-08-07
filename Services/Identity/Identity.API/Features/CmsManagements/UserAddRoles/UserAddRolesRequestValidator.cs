using FluentValidation;

namespace Identity.API.Features.CmsManagements.UserAddRoles
{
    public class UserAddRolesRequestValidator : AbstractValidator<UserAddRolesRequest>
    {
        public UserAddRolesRequestValidator()
        {
            RuleFor(request => request.UserId).NotEqual(Guid.Empty);
            RuleFor(request => request.Roles).NotNull();
        }
    }
}
