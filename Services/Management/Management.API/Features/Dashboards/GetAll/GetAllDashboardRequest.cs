using MediatR;
using SadeceMotor.Shared.Models;

namespace Management.API.Features.Dashboards.GetAll;

public class GetAllDashboardRequest(string roleName, string token) : IRequest<Response<GetAllDashboardResponse>>
{
    public string RoleName { get; } = roleName;
    public string Token { get; } = token;
}