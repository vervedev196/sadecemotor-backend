using MediatR;
using SadeceMotor.Shared.Models;

namespace Social.API.Features.Albums.AddImage;

public class AddAlbumImageRequest(Guid accountId, IFormFile file) : IRequest<Response<AddAlbumImageResponse>>
{
    public Guid AccountId { get; } = accountId;
    public IFormFile File { get; } = file;
}