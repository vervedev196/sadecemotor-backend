using System.Web;
using MassTransit;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using SadeceMotor.Shared.Contracts.Social.Conversations;
using SadeceMotor.Shared.Extensions;
using Social.Data.Relational.Entities;
using Social.Data.Relational.Enums;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.ConversationMessages;
using Social.Data.Relational.Specifications.Conversations;
using Social.Data.Relational.Specifications.Friendships;

namespace Social.API.Hubs.Conversations;

[Authorize]
public class ConversationHub(
    IBus bus,
    IConversationComplainRepository conversationComplainRepository,
    IConversationRepository conversationRepository,
    IConversationMessageRepository conversationMessageRepository,
    IFriendshipRepository friendshipRepository
) : Hub<IConversationHubClient>
{
    public async Task GetConversationByAccountId(Guid accountId)
    {
        var from = Guid.Parse(Context.UserIdentifier);
        var conversationSpecification = new GetConversationByAccountsSpecification(from, accountId);
        var conversation = conversationRepository.Get(conversationSpecification);

        if (conversation == null)
        {
            return;
        }

        await Clients.Caller.GetConversationByAccountIdReceived(conversation.ConversationId);
    }

    public async Task Complain(Guid conversationId, string reason)
    {
        var conversationSpecification = new GetConversationByIdSpecification(conversationId);
        var conversation = conversationRepository.Get(conversationSpecification);

        if (conversation == null)
        {
            return;
        }

        if (conversation.ClosedUtc.HasValue)
        {
            return;
        }

        var from = Guid.Parse(Context.UserIdentifier);
        if (conversation.FromAccountId != from && conversation.ToAccountId != from)
        {
            return;
        }

        var conversationComplain = new ConversationComplain(conversationId, from, reason, "System");
        conversationComplainRepository.Add(conversationComplain);

        conversation.Close(from);

        await conversationComplainRepository.SaveAsync();
        await Clients.Caller.ConversationComplained(conversationId);
    }

    public async Task DeleteConversation(Guid conversationId)
    {
        var conversationSpecification = new GetConversationByIdSpecification(conversationId);
        var conversation = conversationRepository.Get(conversationSpecification);

        if (conversation == null)
        {
            return;
        }

        var from = Guid.Parse(Context.UserIdentifier);
        if (conversation.FromAccountId != from && conversation.ToAccountId != from)
        {
            return;
        }

        if (conversation.FromAccountId == from)
        {
            conversation.DeleteFromMessage();
        }
        else
        {
            conversation.DeleteToMessage();
        }

        conversationRepository.Update(conversation);
        await conversationRepository.SaveAsync();

        await Clients.Caller.ConversationDeleted(conversationId);
    }

    public async Task GetConversations()
    {
        var from = Guid.Parse(Context.UserIdentifier);
        var conversationsSpecification = new GetConversationByAccountIdSpecification(from, "Messages");
        var conversations = conversationRepository.GetAll(conversationsSpecification).ToList();

        var conversationList = new List<ConversationResponse>();
        foreach (var conversation in conversations)
        {
            ConversationResponse response = null;
            if (conversation.FromAccountId == from)
            {
                response = new ConversationResponse
                {
                    ConversationId = conversation.ConversationId,
                    FromAccountId = conversation.FromAccountId,
                    FromUserName = conversation.FromUserName,
                    FromFullName = conversation.FromFullName,
                    FromImageUrl = conversation.FromImageUrl?.ToAbsoluteUrl(),
                    FromLastDeletedUtc = conversation.FromLastDeletedUtc,
                    ToAccountId = conversation.ToAccountId,
                    ToFullName = conversation.ToFullName,
                    ToUserName = conversation.ToUserName,
                    ToImageUrl = conversation.ToImageUrl?.ToAbsoluteUrl(),
                    ToLastDeletedUtc = conversation.ToLastDeletedUtc,
                    LastActivityUtc = conversation.LastActivityUtc,
                    UnreadMessageCount = conversation.Messages.Count(message => message.ToAccountId == conversation.FromAccountId && !message.Read)
                };
            }
            else
            {
                response = new ConversationResponse
                {
                    ConversationId = conversation.ConversationId,
                    FromAccountId = conversation.ToAccountId,
                    FromUserName = conversation.ToUserName,
                    FromFullName = conversation.ToFullName,
                    FromImageUrl = conversation.ToImageUrl?.ToAbsoluteUrl(),
                    FromLastDeletedUtc = conversation.ToLastDeletedUtc,
                    ToAccountId = conversation.FromAccountId,
                    ToUserName = conversation.FromUserName,
                    ToFullName = conversation.FromFullName,
                    ToImageUrl = conversation.FromImageUrl?.ToAbsoluteUrl(),
                    LastActivityUtc = conversation.LastActivityUtc,
                    ToLastDeletedUtc = conversation.FromLastDeletedUtc,
                    UnreadMessageCount = conversation.Messages.Count(message => message.FromAccountId == conversation.FromAccountId && !message.Read)
                };
            }

            conversationList.Add(response);
        }

        conversationList = conversationList.OrderByDescending(cr => cr.LastActivityUtc ?? DateTime.MinValue).ToList();

        await Clients.Caller.ConversationsReceived(conversationList);
    }

    public async Task GetConversation(Guid conversationId, DateTime startDate, DateTime endDate)
    {
        var conversationSpecification = new GetConversationByIdSpecification(conversationId);
        var conversation = conversationRepository.Get(conversationSpecification);

        if (conversation == null)
        {
            return;
        }

        if (conversation.ClosedUtc.HasValue)
        {
            return;
        }

        var from = Guid.Parse(Context.UserIdentifier);
        if (conversation.FromAccountId == from && conversation.FromLastDeletedUtc.HasValue)
        {
            startDate = conversation.FromLastDeletedUtc.Value > startDate ? conversation.FromLastDeletedUtc.Value : startDate;
        }
        else if (conversation.ToAccountId == from && conversation.ToLastDeletedUtc.HasValue)
        {
            startDate = conversation.ToLastDeletedUtc.Value > startDate ? conversation.ToLastDeletedUtc.Value : startDate;
        }

        var conversationMessagesSpecification = new GetConversationMessagesByConversationIdSpecification(conversationId, startDate, endDate);
        var conversationMessages = conversationMessageRepository.GetAll(conversationMessagesSpecification);

        var messages = conversationMessages.Select(conversationMessage => new ConversationMessageResponse
            {
                ConversationMessageId = conversationMessage.ConversationMessageId,
                ConversationId = conversationMessage.ConversationId,
                FromAccountId = conversationMessage.FromAccountId,
                ToAccountId = conversationMessage.ToAccountId,
                Message = conversationMessage.Message,
                Read = conversationMessage.Read,
                ReadUtc = conversationMessage.ReadUtc,
                CreatedUtc = conversationMessage.CreatedUtc
            })
            .ToList();

        var lastMessageSpecification = new GetLastConversationMessageByConversationIdSpecification(conversationId, startDate);
        var lastMessage = conversationMessageRepository.Get(lastMessageSpecification);

        await Clients.Caller.ConversationReceived(messages, startDate, endDate, startDate < endDate ? lastMessage?.CreatedUtc : null);
    }

    public async Task SendMessage(Guid to, string message)
    {
        var from = Guid.Parse(Context.UserIdentifier);
        if (from == Guid.Empty)
        {
            return;
        }

        var friendshipSpecification = new GetFriendshipByStatusSpecification(from, to, FriendshipStatus.Accepted);
        var friendship = friendshipRepository.Get(friendshipSpecification);

        if (friendship == null)
        {
            await Clients.Caller.MessageCannotSent(to, message);
            return;
        }

        var conversationSpecification = new GetConversationByAccountsSpecification(from, to);
        var conversation = conversationRepository.Get(conversationSpecification);

        if (conversation == null)
        {
            if (friendship.FromAccountId == from)
            {
                conversation = new Conversation
                (
                    from,
                    friendship.FromUserName,
                    friendship.FromFullName,
                    friendship.FromProfilePicture,
                    to,
                    friendship.ToUserName,
                    friendship.ToFullName,
                    friendship.ToProfilePicture
                );
            }
            else
            {
                conversation = new Conversation
                (
                    from,
                    friendship.ToUserName,
                    friendship.ToFullName,
                    friendship.ToProfilePicture,
                    to,
                    friendship.FromUserName,
                    friendship.FromFullName,
                    friendship.FromProfilePicture);
            }

            conversation.ChangeLastActivity();
            conversationRepository.Update(conversation);

            conversationRepository.Add(conversation);
            await conversationRepository.SaveAsync();
            await Clients.User(from.ToString()).NewConversationReceived(conversation);
            await Clients.User(to.ToString()).NewConversationReceived(conversation);
        }
        else
        {
            if (conversation.ClosedUtc.HasValue)
            {
                return;
            }

            conversation = conversationRepository.Get(conversationSpecification);
            conversation.ChangeLastActivity();
            conversationRepository.Update(conversation);
        }

        var conversationMessage = new ConversationMessage(conversation.ConversationId, from, to, HttpUtility.HtmlEncode(message));
        conversationMessageRepository.Add(conversationMessage);
        await conversationMessageRepository.SaveAsync();

        await Clients.Caller.MessageSent(to, conversation.ConversationId, conversationMessage.ConversationMessageId, conversationMessage.Message);
        await Clients.User(to.ToString()).NewMessageReceived(from, conversation.ConversationId, conversationMessage.ConversationMessageId, conversationMessage.Message);
        var fullName = conversation.FromAccountId == from ? conversation.FromFullName : conversation.ToFullName;
        await bus.Publish(new ConversationMessageReceived
            (
                from == conversation.FromAccountId ? conversation.FromAccountId : conversation.ToAccountId,
                from == conversation.FromAccountId ? conversation.ToAccountId : conversation.FromAccountId,
                fullName,
                conversation.FromAccountId == from ? conversation.FromImageUrl : conversation.ToImageUrl
            )
        );
    }

    public async Task MarkAsRead(Guid messageId)
    {
        var conversationMessageSpecification = new GetConversationMessageByIdSpecification(messageId, "Conversation");
        var conversationMessage = conversationMessageRepository.Get(conversationMessageSpecification);

        if (conversationMessage == null)
        {
            return;
        }

        var from = Guid.Parse(Context.UserIdentifier);
        var to = conversationMessage.FromAccountId == from ? conversationMessage.ToAccountId : conversationMessage.FromAccountId;
        if (from == to)
        {
            return;
        }

        if (conversationMessage.Conversation.ClosedUtc.HasValue)
        {
            return;
        }

        conversationMessage.MarkAsRead();
        conversationMessageRepository.Update(conversationMessage);
        await conversationMessageRepository.SaveAsync();

        await Clients.Caller.MessageReadReceived(from, messageId);
        await Clients.User(to.ToString()).MessageReadReceived(from, messageId);
    }
}