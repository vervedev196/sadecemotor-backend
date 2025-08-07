using MediatR;
using Social.API.Constants;
using Social.API.Exceptions;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.AlbumImages;
using Social.Data.Relational.Specifications.Albums;

namespace Social.API.Features.Albums.DeleteImage;

public class DeleteAlbumImageRequestHandler(IAlbumRepository albumRepository, IAlbumImageRepository albumImageRepository) : IRequestHandler<DeleteAlbumImageRequest>
{
    public async Task Handle(DeleteAlbumImageRequest request, CancellationToken cancellationToken)
    {
        var albumSpecification = new GetAlbumByAccountIdSpecification(request.AccountId, request.AlbumId, "Images");
        var album = albumRepository.Get(albumSpecification);

        if (album == null)
        {
            throw new AlbumNotFoundException(ErrorMessages.AlbumNotFound);
        }
        
        if (album.AccountId != request.AccountId)
        {
            throw new ForbiddenException(ErrorMessages.Forbidden);
        }

        var imageSpecification = new GetAlbumImageByIdSpecification(request.AlbumId, request.ImageId);
        var image = albumImageRepository.Get(imageSpecification);

        if (image == null)
        {
            throw new AlbumImageNotFoundException(ErrorMessages.AlbumImageNotFound);
        }
        
        albumImageRepository.Remove(image);
        await albumImageRepository.SaveAsync(cancellationToken);
    }
}