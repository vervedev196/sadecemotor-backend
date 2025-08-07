using ClassifiedAds.Data.Relational.Enums;
using MediatR;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.ClassifiedAdMedias.CmsMediaAdded;

public class CreateCmsClassifiedAdMediaRequest : LoggableRequest, IRequest<Response<CreateCmsClassifiedAdMediaResponse>>
{
    internal Guid ClassifiedAdId { get; set; }
    public bool IsCover { get; set; }
    public int Order { get; set; }
    public int RotateAngle { get; set; }
    public IFormFile File { get; set; }
    public ClassifiedAdMediaType MediaType { get; set; }
    internal string CreatedBy { get; set; }
    public override LoggableRequestModel Loggable { get; } = new(ignoreRequestBody: true);
}