using Identity.Data.Relational.Interfaces;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Identity.API.Features.Reports.GetActivePassiveAccountByDate;

public class GetActivePassiveAccountByDateRequestHandler(IAccountRepository accountRepository) : IRequestHandler<GetActivePassiveAccountByDateRequest, Response<GetActivePassiveAccountByDateResponse>>
{
    public Task<Response<GetActivePassiveAccountByDateResponse>> Handle(GetActivePassiveAccountByDateRequest request, CancellationToken cancellationToken)
    {
        var passiveCount = accountRepository.GetActivePassiveAccountCountByDate(false, request.StartDate, request.EndDate);
        var activeCount = accountRepository.GetActivePassiveAccountCountByDate(true, request.StartDate, request.EndDate);

        var result = new GetActivePassiveAccountByDateResponse(activeCount, passiveCount);
        var response = new Response<GetActivePassiveAccountByDateResponse>(result);

        return Task.FromResult(response);
    }
}