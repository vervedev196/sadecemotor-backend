using AutoMapper;

namespace Social.API.Features.Communities.CreatePost;

public class CreateCommunityPostResponseMapping : Profile
{
    public CreateCommunityPostResponseMapping()
    {
        CreateMap<CreateCommunityPostRequest, CreateCommunityPostResponse>()
            .ReverseMap();

        CreateMap<CreateCommunityPostRequestClassified, CreateCommunityPostResponseClassified>()
            .ReverseMap();
    }
}