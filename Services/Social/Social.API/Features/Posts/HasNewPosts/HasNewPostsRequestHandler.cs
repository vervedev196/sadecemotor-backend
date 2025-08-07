using MediatR;
using SadeceMotor.Shared.Models;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.Posts;

namespace Social.API.Features.Posts.HasNewPosts;

public class HasNewPostsRequestHandler(IPostRepository postRepository) : IRequestHandler<HasNewPostsRequest, Response<HasNewPostsResponse>>
{
    public Task<Response<HasNewPostsResponse>> Handle(HasNewPostsRequest request, CancellationToken cancellationToken)
    {
        var postsSpecification = new HasNewPostsSpecification(request.From.Value);
        var posts = postRepository.Count(postsSpecification);
        
        var result = new HasNewPostsResponse(request.From, posts);
        var response = new Response<HasNewPostsResponse>(result);

        return Task.FromResult(response);
    }
}