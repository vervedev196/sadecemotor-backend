using AutoMapper;
using MediatR;
using SadeceMotor.Shared.Models;
using Social.API.Constants;
using Social.API.Exceptions;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.Albums;

namespace Social.API.Features.Albums.GetDefaultAlbum;

public class GetDefaultAlbumRequestHandler(IAlbumRepository albumRepository, IMapper mapper) : IRequestHandler<GetDefaultAlbumRequest, Response<GetDefaultAlbumResponse>>
{
    public Task<Response<GetDefaultAlbumResponse>> Handle(GetDefaultAlbumRequest request, CancellationToken cancellationToken)
    {
        var albumSpecification = new GetDefaultAlbumByAccountIdSpecification(request.AccountId, "Images");
        var album = albumRepository.Get(albumSpecification);

        if (album == null)
        {
            throw new AlbumNotFoundException(ErrorMessages.AlbumNotFound);
        }

        var result = mapper.Map<GetDefaultAlbumResponse>(album);
        var response = new Response<GetDefaultAlbumResponse>(result);
        
        return Task.FromResult(response);
    }
}