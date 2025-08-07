using MediatR;
using Microsoft.AspNetCore.SignalR;
using SadeceMotor.Shared.Models;
using Social.API.Constants;
using Social.API.Exceptions;
using Social.API.Hubs.Conversations;
using Social.Data.Relational.Entities;
using Social.Data.Relational.Enums;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.Conversations;
using Social.Data.Relational.Specifications.Friendships;

namespace Social.API.Features.Posts.ShareWithDirectMessage;

public class ShareWithDirectMessageRequestHandler(
    IConversationRepository conversationRepository,
    IConversationMessageRepository conversationMessageRepository,
    IFriendshipRepository friendshipRepository,
    IHubContext<ConversationHub, IConversationHubClient> conversationHubContext)
    : IRequestHandler<ShareWithDirectMessageRequest, Response<ShareWithDirectMessageResponse>>
{
    public async Task<Response<ShareWithDirectMessageResponse>> Handle(ShareWithDirectMessageRequest request, CancellationToken cancellationToken)
    {
        var friendshipSpecification = new GetFriendshipByStatusSpecification(request.AccountId, request.To, FriendshipStatus.Accepted);
        var friendship = friendshipRepository.Get(friendshipSpecification);

        if (friendship == null)
        {
            throw new FriendshipNotFoundException(ErrorMessages.FriendshipNotFound);
        }

        var conversationSpecification = new GetConversationByAccountsSpecification(request.AccountId, request.To);
        var conversation = conversationRepository.Get(conversationSpecification);

        if (conversation == null)
        {
            conversation = friendship.FromAccountId == request.AccountId
                ? new Conversation
                (
                    request.AccountId,
                    friendship.FromUserName,
                    friendship.FromFullName,
                    friendship.FromProfilePicture,
                    request.To,
                    friendship.ToUserName,
                    friendship.ToFullName,
                    friendship.ToProfilePicture
                )
                : new Conversation
                (
                    request.To,
                    friendship.ToUserName,
                    friendship.ToFullName,
                    friendship.ToProfilePicture,
                    request.AccountId,
                    friendship.FromUserName,
                    friendship.FromFullName,
                    friendship.FromProfilePicture
                );

            conversationRepository.Add(conversation);
            await conversationRepository.SaveAsync(cancellationToken);

            await conversationHubContext.Clients.User(request.AccountId.ToString()).NewConversationReceived(conversation);
            await conversationHubContext.Clients.User(request.To.ToString()).NewConversationReceived(conversation);
        }

        var conversationMessage = new ConversationMessage(conversation.ConversationId, request.AccountId, request.To, request.Message);
        conversationMessageRepository.Add(conversationMessage);
        await conversationMessageRepository.SaveAsync(cancellationToken);

        await conversationHubContext.Clients.User(request.To.ToString()).NewMessageReceived(request.AccountId, conversation.ConversationId, conversationMessage.ConversationMessageId, request.Message);

        var response = new Response<ShareWithDirectMessageResponse>
        {
            Data = new ShareWithDirectMessageResponse
            {
                ConversationId = conversation.ConversationId,
                MessageId = conversationMessage.ConversationMessageId
            }
        };

        return response;
    }
}