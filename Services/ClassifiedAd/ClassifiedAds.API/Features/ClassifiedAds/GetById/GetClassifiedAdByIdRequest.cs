using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.ClassifiedAds.GetById;

public class GetClassifiedAdByIdRequest:IRequest<Response<GetClassifiedAdByIdResponse>>
{
    public Guid ClassifiedAdId { get; set; }

    public GetClassifiedAdByIdRequest(Guid classifiedAdId)
    {
        ClassifiedAdId = classifiedAdId;
    }
}