using AutoMapper;
using Identity.Data.Relational.Interfaces;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Identity.API.Features.Reports.GetActivePassiveCountByAccountType;

public class GetActivePassiveCountByAccountTypeRequestHandler(IAccountRepository accountRepository, IMapper mapper) : IRequestHandler<GetActivePassiveCountByAccountTypeRequest, Response<List<GetActivePassiveCountByAccountTypeResponse>>>
{
    public async Task<Response<List<GetActivePassiveCountByAccountTypeResponse>>> Handle(GetActivePassiveCountByAccountTypeRequest request, CancellationToken cancellationToken)
    {
        var activePassiveGroup = accountRepository.GetActivePassiveCountGroupByAccountType();

        var result = mapper.Map<List<GetActivePassiveCountByAccountTypeResponse>>(activePassiveGroup);
        var response = new Response<List<GetActivePassiveCountByAccountTypeResponse>>(result);

        return response;
    }
}