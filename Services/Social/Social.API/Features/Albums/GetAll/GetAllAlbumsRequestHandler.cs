using AutoMapper;
using MediatR;
using SadeceMotor.Shared.Models;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.Albums;

namespace Social.API.Features.Albums.GetAll;

public class GetAllAlbumsRequestHandler(IAlbumRepository albumRepository, IMapper mapper) : IRequestHandler<GetAllAlbumsRequest, Response<List<GetAllAlbumsResponse>>>
{
    public Task<Response<List<GetAllAlbumsResponse>>> Handle(GetAllAlbumsRequest request, CancellationToken cancellationToken)
    {
        var albumsSpecification = new GetAlbumsByAccountIdSpecification(request.AccountId, "Images");
        var albums = albumRepository.GetAll(albumsSpecification);
        
        var result = mapper.Map<List<GetAllAlbumsResponse>>(albums);
        var response = new Response<List<GetAllAlbumsResponse>>(result);
        return Task.FromResult(response);
    }
}