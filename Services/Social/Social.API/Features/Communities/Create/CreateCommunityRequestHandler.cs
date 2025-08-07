using AutoMapper;
using MediatR;
using SadeceMotor.Shared.Contracts.Social.Communities;
using SadeceMotor.Shared.Models;
using SadeceMotor.Shared.Services;
using Social.API.Constants;
using Social.API.Exceptions;
using Social.Data.Relational.Specifications.Communities;
using Social.Data.Relational.Entities;
using Social.Data.Relational.Interfaces;

namespace Social.API.Features.Communities.Create;

public class CreateCommunityRequestHandler(MassTransit.IBus bus, ICommunityRepository communityRepository, IAccountCommunityRepository accountCommunityRepository, IMapper mapper)
    : IRequestHandler<CreateCommunityRequest, Response<CreateCommunityResponse>>
{
    public async Task<Response<CreateCommunityResponse>> Handle(CreateCommunityRequest request, CancellationToken cancellationToken)
    {
        var identity = await IdentityGrpcClient.GetAccountById(request.AccountId, cancellationToken);
        if (identity == null)
        {
            throw new AccountNotFoundException(ErrorMessages.AccountNotFound);
        }

        var fullName = $"{identity.FirstName} {identity.LastName}";
        var communitySpecification = new GetCommunityByNameSpecification(request.Name);
        var community = communityRepository.Get(communitySpecification);

        if (community != null)
        {
            throw new CommunityAlreadyExistsException(ErrorMessages.CommunityAlreadyExists);
        }

        community = new Community(request.AccountId, request.Name, request.LogoUrl, request.CoverUrl, request.Type, request.Description, request.CreatedBy);
        communityRepository.Add(community);

        var accountCommunity = new AccountCommunity(request.AccountId, community.CommunityId, fullName, identity.UserName, identity.ImageUrl);
        accountCommunity.Accept();
        accountCommunityRepository.Add(accountCommunity);

        await communityRepository.SaveAsync(cancellationToken);
        await bus.Publish(new CommunityCreated(community.CommunityId), cancellationToken);

        var result = mapper.Map<CreateCommunityResponse>(community);
        var response = new Response<CreateCommunityResponse>(result);
        return response;
    }
}