using MediatR;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Models;

namespace Identity.API.Features.BusinessAccounts.UpdateStoreInfo;

public class UpdateStoreInfoRequest : LoggableRequest, IRequest
{
    internal Guid AccountId { get; set; }
    public string StoreName { get; set; }
    public IFormFile? StoreLogoFile { get; set; }
    public string StoreDescription { get; set; }
    public override LoggableRequestModel Loggable { get; } = new(ignoreRequestBody: true);
}