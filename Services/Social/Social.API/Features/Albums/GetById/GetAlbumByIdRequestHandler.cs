using AutoMapper;
using MediatR;
using SadeceMotor.Shared.Models;
using Social.API.Constants;
using Social.API.Exceptions;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.Albums;

namespace Social.API.Features.Albums.GetById;

public class GetAlbumByIdRequestHandler(IAlbumRepository albumRepository, IMapper mapper) : IRequestHandler<GetAlbumByIdRequest, Response<GetAlbumByIdResponse>>
{
    public Task<Response<GetAlbumByIdResponse>> Handle(GetAlbumByIdRequest request, CancellationToken cancellationToken)
    {
        var albumsSpecification = new GetAlbumByAccountIdSpecification(request.AccountId, request.AlbumId, "Images");
        var album = albumRepository.Get(albumsSpecification);

        if (album == null)
        {
            throw new AlbumNotFoundException(ErrorMessages.AlbumNotFound);
        }
        
        var result = mapper.Map<GetAlbumByIdResponse>(album);
        var response = new Response<GetAlbumByIdResponse>(result);
        return Task.FromResult(response);
    }
}