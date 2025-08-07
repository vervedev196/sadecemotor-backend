using AutoMapper;
using Identity.Data.Relational.Interfaces;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Identity.API.Features.Reports.GetActivePassiveCountByGender;

public class GetActivePassiveCountByGenderRequestHandler(IAccountRepository accountRepository, IMapper mapper) : IRequestHandler<GetActivePassiveCountByGenderRequest, Response<List<GetActivePassiveCountByGenderResponse>>>
{
    public async Task<Response<List<GetActivePassiveCountByGenderResponse>>> Handle(GetActivePassiveCountByGenderRequest request, CancellationToken cancellationToken)
    {
        var activePassiveGroup = accountRepository.GetActivePassiveCountGroupByGender();

        var result = mapper.Map<List<GetActivePassiveCountByGenderResponse>>(activePassiveGroup);
        var response = new Response<List<GetActivePassiveCountByGenderResponse>>(result);

        return response;
    }
}