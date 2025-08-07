using MediatR;
using SadeceMotor.Shared.Models;

namespace Identity.API.Features.Report.GenderTypeReport;

public class GetReportByGenderAndAccountTypeRequest:IRequest<Response<List<GetReportByGenderAndAccountTypeResponse>>>
{
    
}