using MediatR;
using Social.API.Constants;
using Social.API.Exceptions;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.Albums;

namespace Social.API.Features.Albums.Delete;

public class DeleteAlbumRequestHandler(IAlbumRepository albumRepository) : IRequestHandler<DeleteAlbumRequest>
{
    public async Task Handle(DeleteAlbumRequest request, CancellationToken cancellationToken)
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

        if (album.IsDefault)
        {
            var albumsSpecification = new GetAlbumsByAccountIdSpecification(request.AccountId);
            var albums = albumRepository.Count(albumsSpecification);

            if (albums > 1)
            {
                throw new DefaultAlbumCannotBeDeletedException(ErrorMessages.DefaultAlbumCannotBeDeleted);
            }
        }
        
        albumRepository.Remove(album);
        await albumRepository.SaveAsync(cancellationToken);
    }
}