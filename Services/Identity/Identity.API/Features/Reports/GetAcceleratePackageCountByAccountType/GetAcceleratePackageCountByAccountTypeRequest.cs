using MediatR;
using SadeceMotor.Shared.Models;

namespace Identity.API.Features.Reports.GetAcceleratePackageCountByAccountType;

public class GetAcceleratePackageCountByAccountTypeRequest : IRequest<Response<List<GetAcceleratePackageCountByAccountTypeResponse>>>
{
}