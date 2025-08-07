using AutoMapper;
using Identity.Data.Relational.Interfaces;
using Identity.Data.Relational.Specifications.Accounts;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Identity.API.Features.Accounts.GetMultipleAccountByIds;

public class GetMultipleAccountByIdsRequestHandler(IAccountRepository accountRepository, IMapper mapper) : IRequestHandler<GetMultipleAccountByIdsRequest,Response<List<GetMultipleAccountByIdsResponse>>>
{
    
    public Task<Response<List<GetMultipleAccountByIdsResponse>>> Handle(GetMultipleAccountByIdsRequest request, CancellationToken cancellationToken)
    {
        var getAccountsSpecification =
            new GetAccountByIdListSpecification(request.Ids.ToList(),"BusinessAccount");
        var accounts = accountRepository.GetAll(getAccountsSpecification).ToList();
        
        var result = mapper.Map<List<GetMultipleAccountByIdsResponse>>(accounts);
        
        return Task.FromResult(new Response<List<GetMultipleAccountByIdsResponse>>(result));
    }
}