using MassTransit;
using MediatR;
using SadeceMotor.Shared.Contracts.Social.Posts;
using Social.Data.ElasticSearch.Interfaces;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.Posts;

namespace Social.API.Features.Posts.ElasticSearchReIndex;

public class ElasticSearchReIndexRequest : IRequest
{
}

public class ElasticSearchReIndexRequestHandler(IPostRepository postRepository, IBus bus, IElasticPostRepository elasticPostRepository) : IRequestHandler<ElasticSearchReIndexRequest>
{
    public async Task Handle(ElasticSearchReIndexRequest request, CancellationToken cancellationToken)
    {
        var postsSpecification = new GetAllPostsSpecification();
        var posts = postRepository.GetAll(postsSpecification);

        foreach (var post in posts)
        {
            await bus.Publish(new PostUpdated(post.PostId), cancellationToken);
        }
    }
}