using AutoMapper;
using MediatR;
using SadeceMotor.Shared.Models;
using Social.API.Constants;
using Social.API.Exceptions;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.Albums;

namespace Social.API.Features.Albums.GetDefaultAlbumByAccountId;

public class GetDefaultAlbumByAccountIdRequestHandler(IAlbumRepository albumRepository, IMapper mapper)
    : IRequestHandler<GetDefaultAlbumByAccountIdRequest, Response<GetDefaultAlbumByAccountIdResponse>>
{
    public Task<Response<GetDefaultAlbumByAccountIdResponse>> Handle(GetDefaultAlbumByAccountIdRequest request, CancellationToken cancellationToken)
    {
        var albumSpecification = new GetDefaultAlbumByAccountIdSpecification(request.AccountId, "Images");
        var album = albumRepository.Get(albumSpecification);

        if (album == null)
        {
            throw new AlbumNotFoundException(ErrorMessages.AlbumNotFound);
        }

        var result = mapper.Map<GetDefaultAlbumByAccountIdResponse>(album);
        var response = new Response<GetDefaultAlbumByAccountIdResponse>(result);

        return Task.FromResult(response);
    }
}