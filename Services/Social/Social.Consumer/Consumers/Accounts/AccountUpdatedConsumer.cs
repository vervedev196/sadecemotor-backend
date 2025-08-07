using MassTransit;
using SadeceMotor.Shared.Contracts.Identity.Accounts;
using SadeceMotor.Shared.Contracts.Social.Communities;
using SadeceMotor.Shared.Contracts.Social.Events;
using SadeceMotor.Shared.Contracts.Social.Posts;
using SadeceMotor.Shared.Services;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.AccountCommunities;
using Social.Data.Relational.Specifications.AccountEvents;
using Social.Data.Relational.Specifications.Comments;
using Social.Data.Relational.Specifications.Conversations;
using Social.Data.Relational.Specifications.EventPosts;
using Social.Data.Relational.Specifications.Friendships;
using Social.Data.Relational.Specifications.Posts;

namespace Social.Consumer.Consumers.Accounts;

public class AccountUpdatedConsumer(
    IPostRepository postRepository,
    ICommentRepository commentRepository,
    IEventPostRepository eventPostRepository,
    IConversationRepository conversationRepository,
    IAccountCommunityRepository accountCommunityRepository,
    IAccountEventRepository accountEventRepository,
    IFriendshipRepository friendshipRepository)
    : IConsumer<AccountUpdatedEvent>
{
    public async Task Consume(ConsumeContext<AccountUpdatedEvent> context)
    {
        var account = await IdentityGrpcClient.GetAccountById(context.Message.AccountId);
        if (string.IsNullOrWhiteSpace(account.AccountId))
        {
            return;
        }

        var accountId = Guid.Parse(account.AccountId);
        var fullName = $"{account.FirstName} {account.LastName}";
        var profilePicture = account.ImageUrl;
        var userName = account.UserName;

        await ChangeFriendshipAccountAsync(accountId, fullName, profilePicture, userName, context.CancellationToken);
        await ChangeConversationAccountAsync(accountId, fullName, profilePicture, context.CancellationToken);
        await ChangeCommentAccountAsync(accountId, fullName, profilePicture, userName, context.CancellationToken);
        
        await ChangePostAccountAsync(accountId, fullName, profilePicture, userName, context, context.CancellationToken);
        await ChangeEventPostAccountAsync(accountId, fullName, profilePicture, userName, context, context.CancellationToken);
        await ChangeEventAccountAsync(accountId, fullName, profilePicture, userName, context, context.CancellationToken);
        await ChangeCommunityAccountAsync(accountId, fullName, profilePicture, userName, context, context.CancellationToken);
    }

    private async Task ChangeCommunityAccountAsync(Guid accountId, string? fullName, string profilePicture, string userName, ConsumeContext<AccountUpdatedEvent> context,
        CancellationToken cancellationToken = default)
    {
        var communityAccountsSpecification = new GetAccountCommunityByAccountIdSpecification(accountId);
        var communityAccounts = accountCommunityRepository.GetAll(communityAccountsSpecification);

        foreach (var communityAccount in communityAccounts)
        {
            communityAccount.ChangeAccountInformation(fullName, profilePicture, userName);
            accountCommunityRepository.Update(communityAccount);
        }

        if (communityAccounts.Any())
        {
            await accountCommunityRepository.SaveAsync(cancellationToken);
            foreach (var communityAccount in communityAccounts)
            {
                await context.Publish(new CommunityUpdated(communityAccount.CommunityId), cancellationToken);
            }
        }
    }

    private async Task ChangeEventAccountAsync(Guid accountId, string? fullName, string profilePicture, string userName, ConsumeContext<AccountUpdatedEvent> context,
        CancellationToken cancellationToken = default)
    {
        var eventAccountsSpecification = new GetAccountEventByAccountIdSpecification(accountId);
        var eventAccounts = accountEventRepository.GetAll(eventAccountsSpecification);

        foreach (var eventAccount in eventAccounts)
        {
            eventAccount.ChangeAccountInformation(fullName, profilePicture, userName);
            accountEventRepository.Update(eventAccount);
        }

        if (eventAccounts.Any())
        {
            await accountEventRepository.SaveAsync(cancellationToken);
            foreach (var eventAccount in eventAccounts)
            {
                await context.Publish(new EventUpdated(eventAccount.EventId), cancellationToken);
            }
        }
    }

    private async Task ChangePostAccountAsync(Guid accountId, string? fullName, string profilePicture, string userName, ConsumeContext<AccountUpdatedEvent> context,
        CancellationToken cancellationToken = default)
    {
        var postsSpecification = new GetPostsByAccountIdSpecification(accountId, "Comments");
        var posts = postRepository.GetAll(postsSpecification);

        foreach (var post in posts)
        {
            if (post.AccountId != accountId)
            {
                continue;   
            }
            
            post.ChangeAccountInformation(fullName, profilePicture, userName);
            postRepository.Update(post);
        }

        if (posts.Any())
        {
            await postRepository.SaveAsync(cancellationToken);
            foreach (var post in posts)
            {
                await context.Publish(new PostUpdated(post.PostId), cancellationToken);
            }
        }
    }

    private async Task ChangeCommentAccountAsync(Guid accountId, string? fullName, string profilePicture, string userName, CancellationToken cancellationToken = default)
    {
        var commentsSpecification = new GetCommentsByAccountIdSpecification(accountId);
        var comments = commentRepository.GetAll(commentsSpecification);

        foreach (var comment in comments)
        {
            comment.ChangeAccountInformation(fullName, profilePicture, userName);
            commentRepository.Update(comment);
        }

        if (comments.Any())
        {
            await commentRepository.SaveAsync(cancellationToken);
        }
    }

    private async Task ChangeEventPostAccountAsync(Guid accountId, string? fullName, string profilePicture, string userName, ConsumeContext<AccountUpdatedEvent> context,
        CancellationToken cancellationToken = default)
    {
        var eventPostsSpecification = new GetEventPostByAccountIdSpecification(accountId, "Comments");
        var eventPosts = eventPostRepository.GetAll(eventPostsSpecification);

        foreach (var eventPost in eventPosts)
        {
            if (eventPost.AccountId != accountId)
            {
                continue;
            }
            
            eventPost.ChangeAccountInformation(fullName, profilePicture, userName);
            eventPostRepository.Update(eventPost);
        }

        if (eventPosts.Any())
        {
            await eventPostRepository.SaveAsync(cancellationToken);
            foreach (var eventPost in eventPosts)
            {
                await context.Publish(new EventUpdated(eventPost.EventId), cancellationToken);
            }
        }
    }

    private async Task ChangeConversationAccountAsync(Guid accountId, string? fullName, string profilePicture, CancellationToken cancellationToken = default)
    {
        var conversationsSpecification = new GetConversationByAccountIdSpecification(accountId);
        var conversations = conversationRepository.GetAll(conversationsSpecification);

        foreach (var conversation in conversations)
        {
            if (conversation.FromAccountId == accountId)
            {
                conversation.ChangeFromAccountInformation(fullName, profilePicture);
            }
            else
            {
                conversation.ChangeToAccountInformation(fullName, profilePicture);
            }

            conversationRepository.Update(conversation);
        }

        if (conversations.Any())
        {
            await conversationRepository.SaveAsync(cancellationToken);
        }
    }

    private async Task ChangeFriendshipAccountAsync(Guid accountId, string fullName, string profilePicture, string userName, CancellationToken cancellationToken = default)
    {
        var friendshipSpecification = new GetFriendshipSpecification(accountId, accountId);
        var friendships = friendshipRepository.GetAll(friendshipSpecification);

        foreach (var friendship in friendships)
        {
            if (friendship.FromAccountId == accountId)
            {
                friendship.ChangeFromAccountInformation(fullName, profilePicture, userName);
            }
            else
            {
                friendship.ChangeToAccountInformation(fullName, profilePicture, userName);
            }

            friendshipRepository.Update(friendship);
        }

        if (friendships.Any())
        {
            await friendshipRepository.SaveAsync(cancellationToken);
        }
    }
}

public class AccountUpdatedConsumerDefinition : ConsumerDefinition<AccountUpdatedConsumer>
{
    public AccountUpdatedConsumerDefinition()
    {
        EndpointName = "social_account_updated";
        ConcurrentMessageLimit = 24;
    }

    protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator, IConsumerConfigurator<AccountUpdatedConsumer> consumerConfigurator, IRegistrationContext context)
    {
        endpointConfigurator.UseMessageRetry(retry => retry.Interval(3, TimeSpan.FromSeconds(2)));
    }
}