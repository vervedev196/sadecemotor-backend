using MediatR;
using SadeceMotor.Shared.Models;

namespace Social.API.Features.Posts.HasNewPosts;

public class HasNewPostsRequest : IRequest<Response<HasNewPostsResponse>>
{
    public DateTime? From { get; set; }
}