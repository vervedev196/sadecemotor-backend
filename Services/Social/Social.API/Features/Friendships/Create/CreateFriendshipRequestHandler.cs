using AutoMapper;
using MassTransit;
using MediatR;
using SadeceMotor.Shared.Contracts.Social.Friendships;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Services;
using Social.API.Constants;
using Social.API.Exceptions;
using Social.Data.Relational.Entities;
using Social.Data.Relational.Enums;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.Friendships;

namespace Social.API.Features.Friendships.Create;

public class CreateFriendshipRequestHandler(IBus bus, IFriendshipRepository friendshipRepository, IMapper mapper) : IRequestHandler<CreateFriendshipRequest, SadeceMotor.Shared.Models.Response<CreateFriendshipResponse>>
{
    public async Task<SadeceMotor.Shared.Models.Response<CreateFriendshipResponse>> Handle(CreateFriendshipRequest request, CancellationToken cancellationToken)
    {
        if (request.FromAccountId == request.ToAccountId)
        {
            throw new CannotAddYourselfAsFriendException(ErrorMessages.CannotAddYourselfAsFriend);
        }
        
        var fromAccount = await IdentityGrpcClient.GetAccountById(request.FromAccountId, cancellationToken);
        if (fromAccount == null)
        {
            throw new AccountNotFoundException(ErrorMessages.AccountNotFound);
        }

        var toAccount = await IdentityGrpcClient.GetAccountById(request.ToAccountId, cancellationToken);
        if (toAccount == null)
        {
            throw new AccountNotFoundException(ErrorMessages.AccountNotFound);
        }
        
        var friendshipSpecification = new GetFriendshipSpecification(request.FromAccountId, request.ToAccountId);
        var friendship = friendshipRepository.Get(friendshipSpecification);
        
        if (friendship != null)
        {
            throw new FriendshipAlreadyExistsException(ErrorMessages.FriendshipAlreadyExists);
        }

        var fromFullName = $"{fromAccount.FirstName} {fromAccount.LastName}";
        var toFullName = $"{toAccount.FirstName} {toAccount.LastName}";

        friendship = new Friendship(
            Guid.Parse(fromAccount.AccountId), 
            fromFullName, 
            fromAccount.ImageUrl, 
            fromAccount.UserName, 
            Guid.Parse(toAccount.AccountId),
            toFullName, 
            toAccount.ImageUrl,
            toAccount.UserName, 
            FriendshipStatus.Pending);
        
        friendshipRepository.Add(friendship);
        await friendshipRepository.SaveAsync(cancellationToken);
        
        await bus.Publish(new FriendshipRequested(friendship.FromAccountId, friendship.FromFullName, friendship.ToAccountId, friendship.ToFullName, fromAccount.ImageUrl.ToAbsoluteUrl()), cancellationToken);

        var result = mapper.Map<CreateFriendshipResponse>(friendship);
        var response = new SadeceMotor.Shared.Models.Response<CreateFriendshipResponse>(result);

        return response;
    }
}