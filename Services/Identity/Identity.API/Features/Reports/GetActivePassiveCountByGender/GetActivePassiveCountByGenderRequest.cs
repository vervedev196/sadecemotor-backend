using MediatR;
using SadeceMotor.Shared.Models;

namespace Identity.API.Features.Reports.GetActivePassiveCountByGender;

public class GetActivePassiveCountByGenderRequest : IRequest<Response<List<GetActivePassiveCountByGenderResponse>>>
{
}