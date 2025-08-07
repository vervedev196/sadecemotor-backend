using MediatR;
using SadeceMotor.Shared.Models;

namespace Identity.API.Features.Reports.GetActivePassiveAccountByDate;

public class GetActivePassiveAccountByDateRequest(DateTime startDate, DateTime endDate) : IRequest<Response<GetActivePassiveAccountByDateResponse>>
{
    public DateTime StartDate { get; set; } = startDate;
    public DateTime EndDate { get; set; } = endDate;
}