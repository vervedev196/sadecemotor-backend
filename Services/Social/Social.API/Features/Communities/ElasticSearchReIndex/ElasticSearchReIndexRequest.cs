using MassTransit;
using MediatR;
using SadeceMotor.Shared.Contracts.Social.Communities;
using Social.Data.ElasticSearch.Interfaces;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.Communities;

namespace Social.API.Features.Communities.ElasticSearchReIndex;

public class ElasticSearchReIndexRequest : IRequest
{
}

public class ElasticSearchReIndexRequestHandler(ICommunityRepository communityRepository, IBus bus, IElasticCommunityRepository elasticCommunityRepository) : IRequestHandler<ElasticSearchReIndexRequest>
{
    public async Task Handle(ElasticSearchReIndexRequest request, CancellationToken cancellationToken)
    {
        var communitiesSpecification = new GetAllCommunitiesSpecification();
        var communities = communityRepository.GetAll(communitiesSpecification);

        foreach (var community in communities)
        {
            await bus.Publish(new CommunityCreated(community.CommunityId), cancellationToken);
        }
    }
}