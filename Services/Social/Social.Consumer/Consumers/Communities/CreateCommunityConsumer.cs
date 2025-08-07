using MassTransit;
using Org.BouncyCastle.Ocsp;
using SadeceMotor.Shared.Contracts.Social.Communities;
using Social.Consumer.Exceptions;
using Social.Data.ElasticSearch.Entities;
using Social.Data.ElasticSearch.Interfaces;
using Social.Data.Relational.Enums;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.Communities;

namespace Social.Consumer.Consumers.Communities;

public class CreateCommunityConsumer(ICommunityRepository communityRepository, IElasticCommunityRepository elasticCommunityRepository) : IConsumer<CommunityCreated>
{
    public Task Consume(ConsumeContext<CommunityCreated> context)
    {
        var communitySpecification = new GetCommunityByIdSpecification(context.Message.CommunityId, "AccountCommunities");
        var community = communityRepository.Get(communitySpecification);

        if (community == null)
        {
            throw new DatabaseException("Community not found");
        }

        var data = new Community
        {
            Id = community.CommunityId,
            OwnerId = community.OwnerId,
            Name = community.Name,
            CreatedBy = community.CreatedBy,
            CreatedAt = community.CreatedUtc,
            ImagePosition = new ElasticImagePosition(0, 0, 0, 0),
            CoverImageUrl = community.CoverImageUrl,
            Description = community.Description,
            LogoUrl = community.LogoUrl,
            PrivacyType = (ElasticCommunityPrivacyType)community.PrivacyType,
            MembersCount = community.AccountCommunities.Count(account => account.AcceptanceStatus == CommunityAcceptanceType.Accepted),
            AccountCommunity = community.AccountCommunities?.Select(account => new ElasticAccountCommunity
            {
                Id = account.AccountCommunityId,
                AccountId = account.AccountId,
                AcceptanceStatus = (ElasticCommunityAcceptanceType)account.AcceptanceStatus,
                AccountFullName = account.AccountFullName,
                UserName = account.UserName,
                ProfilePictureUrl = account.ProfilePictureUrl
            }).ToList()
        };

        if (community.ImagePosition != null)
        {
            data.ImagePosition = new ElasticImagePosition
            (
                community.ImagePosition.Top,
                community.ImagePosition.Right,
                community.ImagePosition.Bottom,
                community.ImagePosition.Left
            );
        }

        elasticCommunityRepository.Create(data);

        return Task.CompletedTask;
    }
}

public class CreateCommunityConsumerDefinition : ConsumerDefinition<CreateCommunityConsumer>
{
    public CreateCommunityConsumerDefinition()
    {
        EndpointName = "create_community";
        ConcurrentMessageLimit = 24;
    }

    protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator, IConsumerConfigurator<CreateCommunityConsumer> consumerConfigurator, IRegistrationContext context)
    {
        endpointConfigurator.UseMessageRetry(retry => retry.Interval(3, TimeSpan.FromSeconds(2)));
    }
}