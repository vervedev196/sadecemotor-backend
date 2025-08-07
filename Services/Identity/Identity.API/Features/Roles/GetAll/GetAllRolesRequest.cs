using MediatR;
using SadeceMotor.Shared.Models;

namespace Identity.API.Features.Roles.GetAll;

public class GetAllRolesRequest : IRequest<Response<List<GetAllRolesResponse>>>
{
    
}