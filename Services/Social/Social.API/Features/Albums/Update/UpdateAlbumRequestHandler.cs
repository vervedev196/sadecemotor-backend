using MediatR;
using Social.API.Constants;
using Social.API.Exceptions;
using Social.Data.Relational.Entities;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.AlbumImages;
using Social.Data.Relational.Specifications.Albums;

namespace Social.API.Features.Albums.Update;

public class UpdateAlbumRequestHandler(IAlbumRepository albumRepository, IAlbumImageRepository albumImageRepository) : IRequestHandler<UpdateAlbumRequest>
{
    public async Task Handle(UpdateAlbumRequest request, CancellationToken cancellationToken)
    {
        var albumSpecification = new GetAlbumByAccountIdSpecification(request.AccountId, request.AlbumId);
        var album = albumRepository.Get(albumSpecification);

        if (album == null)
        {
            throw new AlbumNotFoundException(ErrorMessages.AlbumNotFound);
        }

        album.Update(request.Name, request.Brand, request.ModifiedBy);
        albumRepository.Update(album);
        
        if (request.Images != null)
        {
            var albumImagesSpecification = new GetAlbumImagesByAlbumIdSpecification(request.AlbumId);
            var albumImages = albumImageRepository.GetAll(albumImagesSpecification).ToList();

            if (albumImages.Count != 0)
            {
                foreach (var albumImage in albumImages)
                {
                    albumImageRepository.Remove(albumImage);
                }
            }
            
            var images = request.Images.Where(image => !string.IsNullOrWhiteSpace(image)).Distinct().ToList();
            foreach (var image in images)
            {
                var albumImage = new AlbumImage(album.AlbumId, image);
                albumImageRepository.Add(albumImage);
            }
        }
        await albumRepository.SaveAsync(cancellationToken);
    }
}