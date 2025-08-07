using MediatR;
using SadeceMotor.Shared.Models;
using Social.API.Constants;
using Social.API.Exceptions;
using Social.Data.Relational.Entities;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.Albums;

namespace Social.API.Features.Albums.Create;

public class CreateAlbumRequestHandler(IAlbumRepository albumRepository, IAlbumImageRepository albumImageRepository) : IRequestHandler<CreateAlbumRequest, Response<CreateAlbumResponse>>
{
    public async Task<Response<CreateAlbumResponse>> Handle(CreateAlbumRequest request, CancellationToken cancellationToken)
    {
        var hasAlbumSpecification = new GetAlbumByNameSpecification(request.AccountId, request.Name!);
        var hasAlbum = albumRepository.Any(hasAlbumSpecification);

        if (hasAlbum)
        {
            throw new AlbumAlreadyExistsException(ErrorMessages.AlbumAlreadyExists);
        }

        var albumsSpecification = new GetAlbumsByAccountIdSpecification(request.AccountId);
        var albums = albumRepository.Count(albumsSpecification);

        var album = new Album(request.AccountId, request.Name, request.Brand!, request.CreatedBy);

        if (albums == 0)
        {
            album.MarkAsDefault();
        }

        if (request.Images != null)
        {
            var images = request.Images.Where(image => !string.IsNullOrWhiteSpace(image)).Distinct().ToList();
            foreach (var image in images)
            {
                var albumImage = new AlbumImage(album.AlbumId, image);
                albumImageRepository.Add(albumImage);
            }
        }
        
        albumRepository.Add(album);
        await albumRepository.SaveAsync(cancellationToken);
        var result = new CreateAlbumResponse
        {
            Id = album.AlbumId,
            Name = request.Name,
            Brand = request.Brand
        };

        var response = new Response<CreateAlbumResponse>(result);
        return response;
    }
}