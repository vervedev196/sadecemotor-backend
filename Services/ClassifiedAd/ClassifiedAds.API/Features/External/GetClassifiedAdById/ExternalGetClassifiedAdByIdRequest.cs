using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.External.GetClassifiedAdById
{
    public class ExternalGetClassifiedAdByIdRequest : IRequest<Response<ExternalGetClassifiedAdByIdResponse>>
    {
        public Guid ClassifiedAdId { get; set; }

        public ExternalGetClassifiedAdByIdRequest(Guid classifiedAdId)
        {
            ClassifiedAdId = classifiedAdId;
        }
    }
}
