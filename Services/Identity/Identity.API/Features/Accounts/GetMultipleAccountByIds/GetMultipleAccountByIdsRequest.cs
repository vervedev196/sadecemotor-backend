using MediatR;
using SadeceMotor.Shared.Models;

namespace Identity.API.Features.Accounts.GetMultipleAccountByIds;

public class GetMultipleAccountByIdsRequest() : IRequest<Response<List<GetMultipleAccountByIdsResponse>>>
{
    public List<Guid> Ids { get; set; }
}