using AutoMapper;
using Social.Data.Relational.Entities;

namespace Social.API.Features.Events.GetLikesById;

public class GetEventLikesByEventIdResponseMapping : Profile
{
    public GetEventLikesByEventIdResponseMapping()
    {
        CreateMap<PostLike, GetEventLikesByEventIdResponse>()
            .ReverseMap();
    }
}