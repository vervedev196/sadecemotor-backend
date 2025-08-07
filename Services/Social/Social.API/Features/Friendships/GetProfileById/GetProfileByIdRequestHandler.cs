using MediatR;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;
using SadeceMotor.Shared.Services;
using Social.API.Constants;
using Social.API.Exceptions;
using Social.Data.Relational.Enums;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.Friendships;

namespace Social.API.Features.Friendships.GetProfileById;

public class GetProfileByIdRequestHandler(IFriendshipRepository friendshipRepository) : IRequestHandler<GetProfileByIdRequest, Response<GetProfileByIdResponse>>
{
    public async Task<Response<GetProfileByIdResponse>> Handle(GetProfileByIdRequest request, CancellationToken cancellationToken)
    {
        var identity = await IdentityGrpcClient.GetAccountById(request.ProfileId, cancellationToken);
        if (string.IsNullOrEmpty(identity.AccountId))
        {
            throw new AccountNotFoundException(ErrorMessages.AccountNotFound);
        }

        var hasRelation = false;
        var isAcceptable = false;
        var requested = false;
        if (request.AccountId != Guid.Empty)
        {
            var friendshipSpecification = new GetFriendshipSpecification(request.AccountId, request.ProfileId);
            var friendship = friendshipRepository.Get(friendshipSpecification);

            if (friendship != null)
            {
                hasRelation = friendship.Status == FriendshipStatus.Accepted;
                requested = friendship.Status == FriendshipStatus.Pending && friendship.FromAccountId == request.AccountId;
                isAcceptable = friendship.Status == FriendshipStatus.Pending && friendship.FromAccountId == request.ProfileId;
            }
        }

        var result = new GetProfileByIdResponse
        {
            AccountId = request.ProfileId,
            Email = identity.Email,
            UserName = identity.UserName,
            FirstName = identity.FirstName,
            LastName = identity.LastName,
            ProfilePhotoUrl = identity.ImageUrl.ToAbsoluteUrl(),
            CoverPhotoUrl = identity.CoverUrl.ToAbsoluteUrl(),
            Phone = identity.Phone,
            HasRelation = hasRelation,
            Requested = requested,
            IsAcceptable = isAcceptable,
            CreatedAt = identity.CreatedUtc.ToDateTime(),
        };

        var response = new Response<GetProfileByIdResponse>(result);
        return response;
    }
}