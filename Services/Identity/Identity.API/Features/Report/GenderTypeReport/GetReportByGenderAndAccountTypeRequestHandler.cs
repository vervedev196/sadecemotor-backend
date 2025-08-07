using AutoMapper;
using Identity.Data.Relational.Interfaces;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Identity.API.Features.Report.GenderTypeReport;

public class GetReportByGenderAndAccountTypeRequestHandler(IAccountRepository accountRepository, IMapper mapper) : IRequestHandler<GetReportByGenderAndAccountTypeRequest, Response<List<GetReportByGenderAndAccountTypeResponse>>>
{
    public Task<Response<List<GetReportByGenderAndAccountTypeResponse>>> Handle(GetReportByGenderAndAccountTypeRequest request, CancellationToken cancellationToken)
    {   
        var queryResponse = accountRepository.GetGroupedAccountsByGenderAndType();
        
        var result = mapper.Map<List<GetReportByGenderAndAccountTypeResponse>>(queryResponse);
        var response = new Response<List<GetReportByGenderAndAccountTypeResponse>>(result);

        return Task.FromResult(response);
    }
}