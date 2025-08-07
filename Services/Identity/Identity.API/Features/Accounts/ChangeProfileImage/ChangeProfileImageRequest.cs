using MediatR;
using SadeceMotor.Shared.Models;

namespace Identity.API.Features.Accounts.ChangeProfileImage;

public class ChangeProfileImageRequest : IRequest<Response<ChangeProfileImageResponse>>
{
    internal Guid AccountId { get; set; }
    public IFormFile File { get; set; }
}