using Newtonsoft.Json;
using MediatR;
using SadeceMotor.Shared.Interfaces;

namespace Identity.API.Features.Accounts.DeleteAccountCoverImage;

public class DeleteAccountCoverImageRequest(Guid accountId, string modifiedBy) : LoggableRequest, IRequest
{
    [JsonIgnore]public Guid AccountId { get; } = accountId;
    [JsonIgnore] public string ModifiedBy { get; set; } = modifiedBy;
}