using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.ClassifiedAdEdits.GetById;

public class GetClassifiedAdEditByIdRequest(Guid classifiedAdId, string roleName) : IRequest<Response<GetClassifiedAdEditByIdResponse>>
{
    public Guid ClassifiedAdEditId { get; } = classifiedAdId;
    public string RoleName { get; } = roleName;
}