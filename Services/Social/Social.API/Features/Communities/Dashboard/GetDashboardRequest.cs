using MediatR;
using SadeceMotor.Shared.Models;

namespace Social.API.Features.Communities.Dashboard;

public class GetDashboardRequest(string roleName) : IRequest<Response<GetDashboardResponse>>
{
    public string RoleName { get; set; } = roleName;
}