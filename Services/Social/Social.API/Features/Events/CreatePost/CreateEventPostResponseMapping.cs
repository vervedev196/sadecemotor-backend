using AutoMapper;

namespace Social.API.Features.Events.CreatePost;

public class CreateEventPostResponseMapping : Profile
{
    public CreateEventPostResponseMapping()
    {
        CreateMap<CreateEventPostRequest, CreateEventPostResponse>()
            .ReverseMap();
    }
}