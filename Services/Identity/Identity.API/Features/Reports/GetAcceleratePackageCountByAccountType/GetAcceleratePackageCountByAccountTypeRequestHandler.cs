using AutoMapper;
using Identity.Data.Relational.Interfaces;
using LinqKit;
using MediatR;
using SadeceMotor.Shared.Models;
using SadeceMotor.Shared.Services;

namespace Identity.API.Features.Reports.GetAcceleratePackageCountByAccountType;

public class GetAcceleratePackageCountByAccountTypeRequestHandler(IAccountRepository accountRepository, IMapper mapper) : IRequestHandler<GetAcceleratePackageCountByAccountTypeRequest, Response<List<GetAcceleratePackageCountByAccountTypeResponse>>>
{
    public async Task<Response<List<GetAcceleratePackageCountByAccountTypeResponse>>> Handle(GetAcceleratePackageCountByAccountTypeRequest request, CancellationToken cancellationToken)
    {
        var accountIdsAsString = await ClassifiedAdGrpcClient.GetAccountIdsHaveAcceleratePackages(cancellationToken);
        var accountIdsAsGuid = new List<Guid>();
        
        accountIdsAsString.AccountIds.ForEach(aid => accountIdsAsGuid.Add(Guid.Parse(aid)));
        var acceleratePackageCountByAccountType = accountRepository.GetAcceleratePackageCountByAccountType(accountIdsAsGuid);

        var result = mapper.Map<List<GetAcceleratePackageCountByAccountTypeResponse>>(acceleratePackageCountByAccountType);
        var response = new Response<List<GetAcceleratePackageCountByAccountTypeResponse>>(result);

        return response;
    }
}