using AutoMapper;
using Identity.API.Constants;
using Identity.Data.Relational.Interfaces;
using Identity.API.Exceptions;
using Identity.Data.Relational.Specifications.BusinessAccounts;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Identity.API.Features.BusinessAccounts.Get;

public class
    GetBusinessAccountRequestHandler(IBusinessAccountRepository businessAccountRepository, IMapper mapper) : IRequestHandler<GetBusinessAccountRequest,
    Response<GetBusinessAccountResponse>>
{
    public Task<Response<GetBusinessAccountResponse>> Handle(GetBusinessAccountRequest request,
        CancellationToken cancellationToken)
    {
        var businessAccountSpecification = new GetBusinessAccountByAccountIdSpecification(request.AccountId, "Account", "Account.AccountPackages.Package");
        var businessAccount = businessAccountRepository.Get(businessAccountSpecification);

        if (businessAccount == null)
        {
            throw new BusinessAccountNotFoundException(ErrorMessages.BusinessAccountNotFound);
        }

        var result = mapper.Map<GetBusinessAccountResponse>(businessAccount);
        return Task.FromResult(new Response<GetBusinessAccountResponse>(result));
    }
}