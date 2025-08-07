using ClassifiedAds.Data.Relational.Enums;
using MediatR;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.External.CreateClassifiedAdMedias
{
    public class ExternalCreateClassifiedAdMediasRequest : LoggableRequest,
        IRequest<Response<ExternalCreateClassifiedAdMediasResponse>>
    {
        internal Guid ClassifiedAdId { get; set; }
        public bool IsCover { get; set; }
        public int Order { get; set; }
        public IFormFile File { get; set; }
        public bool ApplyWatermark { get; set; } = true;
        public ClassifiedAdMediaType MediaType { get; set; }
        internal string CreatedBy { get; set; }
        public override LoggableRequestModel Loggable { get; } = new(ignoreRequestBody: true);
    }
}