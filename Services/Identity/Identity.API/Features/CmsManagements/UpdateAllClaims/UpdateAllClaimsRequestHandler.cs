using Identity.Data.Relational.Entities;
using Identity.Data.Relational.Interfaces;
using Identity.Data.Relational.Specifications.Claims;
using MediatR;
using SadeceMotor.Shared.Constants;
using System.Reflection;

namespace Identity.API.Features.CmsManagements.UpdateAllClaims
{
    public class UpdateAllClaimsRequestHandler(IClaimRepository claimRepository) : IRequestHandler<UpdateAllClaimsRequest>
    {
        public async Task Handle(UpdateAllClaimsRequest request, CancellationToken cancellationToken)
        {
            var claimList = new List<KeyValuePair<string, string>>();

            foreach (var field in typeof(ClaimConstants).GetFields(BindingFlags.Public | BindingFlags.Static))
            {
                claimList.Add(new KeyValuePair<string, string>(field.Name, (string)field.GetValue(null)));
            }

            foreach (var item in claimList)
            {
                var claimSpecification = new GetClaimByValueSpecification(item.Value);
                var claim = claimRepository.Any(claimSpecification);

                if (!claim)
                {
                    claimRepository.Add(new Claim(item.Key, item.Value, string.Empty));
                }

            }
            await claimRepository.SaveAsync(cancellationToken);
        }
    }
}