using MediatR;
using SadeceMotor.Shared.Models;

namespace Identity.API.Features.Versions.GetLatest;

public class GetLatestVersionRequest : IRequest<Response<GetLatestVersionResponse>>
{
}