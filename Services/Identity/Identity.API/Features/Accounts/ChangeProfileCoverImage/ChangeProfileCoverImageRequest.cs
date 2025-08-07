using MediatR;
using SadeceMotor.Shared.Models;

namespace Identity.API.Features.Accounts.ChangeProfileCoverImage;

public class ChangeProfileCoverImageRequest : IRequest<Response<ChangeProfileCoverImageResponse>>
{
    internal Guid AccountId { get; set; }
    public IFormFile File { get; set; }
}