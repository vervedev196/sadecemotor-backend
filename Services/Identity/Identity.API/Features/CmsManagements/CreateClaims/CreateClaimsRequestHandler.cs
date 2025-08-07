using Identity.API.Constants;
using Identity.API.Exceptions;
using Identity.Data.Relational.Entities;
using Identity.Data.Relational.Interfaces;
using Identity.Data.Relational.Specifications.Claims;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Identity.API.Features.CmsManagements.CreateClaims
{
    public class CreateClaimsRequestHandler(IClaimRepository claimRepository): IRequestHandler<CreateClaimsRequest, Response<CreateClaimsResponse>>
    {
        public async Task<Response<CreateClaimsResponse>> Handle(CreateClaimsRequest request, CancellationToken cancellationToken)
        {
            var claimSpecification = new GetClaimByValueSpecification(request.Value);
            var claim = claimRepository.Any(claimSpecification);

            if (claim)
            {
                throw new ClaimAlreadyExistException(ErrorMessages.ClaimAlreadyExist);
            }

            var createClaim = new Claim(request.Name, request.Value, request.Description);

            claimRepository.Add(createClaim);
            await claimRepository.SaveAsync(cancellationToken);

            var result = new CreateClaimsResponse() { Id = createClaim.ClaimId };
            var response = new Response<CreateClaimsResponse>(result);
            return response;
        }
    }
}
