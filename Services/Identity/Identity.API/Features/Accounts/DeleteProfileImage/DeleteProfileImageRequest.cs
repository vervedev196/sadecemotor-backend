using MediatR;
using SadeceMotor.Shared.Interfaces;

namespace Identity.API.Features.Accounts.DeleteProfileImage;

public class DeleteProfileImageRequest(Guid accountId) : LoggableRequest, IRequest
{
    public Guid AccountId { get; } = accountId;
}