using MediatR;
using SadeceMotor.Shared.Interfaces;

namespace Identity.API.Features.Accounts.DeleteProfileCoverImage;

public class DeleteProfileCoverImageRequest(Guid accountId) : LoggableRequest, IRequest
{
    public Guid AccountId { get; } = accountId;
}