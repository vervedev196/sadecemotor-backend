using MediatR;
using Social.API.Constants;
using Social.API.Exceptions;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.Albums;

namespace Social.API.Features.Albums.MarkAsDefault;

public class MarkAlbumAsDefaultRequestHandler(IAlbumRepository albumRepository) : IRequestHandler<MarkAlbumAsDefaultRequest>
{
    public async Task Handle(MarkAlbumAsDefaultRequest request, CancellationToken cancellationToken)
    {
        var albumSpecification = new GetAlbumByAccountIdSpecification(request.AccountId, request.AlbumId);
        var album = albumRepository.Get(albumSpecification);

        if (album == null)
        {
            throw new AlbumNotFoundException(ErrorMessages.AlbumNotFound);
        }

        album.MarkAsDefault();
        albumRepository.Update(album);
        
        var defaultAlbumSpecification = new GetDefaultAlbumByAccountIdSpecification(request.AccountId);
        var defaultAlbum = albumRepository.Get(defaultAlbumSpecification);

        if (defaultAlbum != null && defaultAlbum.AlbumId != album.AlbumId)
        {
            defaultAlbum.UnMarkAsDefault();
            albumRepository.Update(defaultAlbum);
        }

        await albumRepository.SaveAsync(cancellationToken);
    }
}