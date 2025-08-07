using MediatR;
using SadeceMotor.Shared.Interfaces;

namespace Identity.API.Features.Accounts.DeleteAccountProfileImage;

public class DeleteAccountProfileImageRequest(Guid accountId, string modifiedBy) : LoggableRequest, IRequest
{
    public Guid AccountId { get; } = accountId;
    public string ModifiedBy { get; set; } = modifiedBy;
}