using AutoMapper;

namespace Social.API.Features.Posts.Create;

public class CreatePostResponseMapping : Profile
{
    public CreatePostResponseMapping()
    {
        CreateMap<CreatePostResponseClassified, CreatePostRequestClassified>()
            .ReverseMap();
        CreateMap<CreatePostResponse, CreatePostRequest>()
            .ReverseMap();
    }
}