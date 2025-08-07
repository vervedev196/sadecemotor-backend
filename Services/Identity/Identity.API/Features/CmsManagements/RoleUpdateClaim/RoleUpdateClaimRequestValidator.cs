using FluentValidation;

namespace Identity.API.Features.CmsManagements.RoleUpdateClaim;

public class RoleUpdateClaimRequestValidator : AbstractValidator<RoleUpdateClaimRequest>
{
    public RoleUpdateClaimRequestValidator()
    {
        RuleFor(request => request.RoleId).NotEqual(Guid.Empty);
        RuleFor(request => request.ClaimId).NotEqual(Guid.Empty);
    }
}