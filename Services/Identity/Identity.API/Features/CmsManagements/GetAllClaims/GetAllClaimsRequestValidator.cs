using FluentValidation;

namespace Identity.API.Features.CmsManagements.GetAllClaims
{
    public class GetAllClaimsRequestValidator : AbstractValidator<GetAllClaimsRequest>
    {
        public GetAllClaimsRequestValidator()
        {
            RuleFor(request => request.RoleId).NotEqual(Guid.Empty);
        }
    }
}
