using MediatR;
using SadeceMotor.Shared.Models;

namespace Identity.API.Features.Reports.GetActivePassiveCountByAccountType;

public class GetActivePassiveCountByAccountTypeRequest : IRequest<Response<List<GetActivePassiveCountByAccountTypeResponse>>>
{
}