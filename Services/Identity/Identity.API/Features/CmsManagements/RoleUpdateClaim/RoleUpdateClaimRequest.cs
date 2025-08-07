using MediatR;

namespace Identity.API.Features.CmsManagements.RoleUpdateClaim;

public class RoleUpdateClaimRequest : IRequest
{
    public Guid RoleId { get; set; }
    public Guid ClaimId { get; set; }
    public bool IsRemoved { get; set; }
}