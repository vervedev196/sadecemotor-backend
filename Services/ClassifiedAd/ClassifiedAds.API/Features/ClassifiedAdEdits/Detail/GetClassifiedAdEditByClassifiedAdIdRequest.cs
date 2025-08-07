using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.ClassifiedAdEdits.Detail;

public class GetClassifiedAdEditByClassifiedAdIdRequest(Guid classifiedAdId, string roleName) : IRequest<Response<GetClassifiedAdEditByClassifiedAdIdResponse>>
{
    public Guid ClassifiedAdId { get; } = classifiedAdId;
    public string RoleName { get; } = roleName;
}