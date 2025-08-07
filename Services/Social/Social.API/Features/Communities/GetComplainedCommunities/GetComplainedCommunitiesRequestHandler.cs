using AutoMapper;
using MediatR;
using SadeceMotor.Shared.Models;
using SadeceMotor.Shared.Services;
using Social.API.Constants;
using Social.API.Exceptions;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.Complains;

namespace Social.API.Features.Communities.GetComplainedCommunities;

public class GetComplainedCommunitiesRequestHandler(ICommunityComplainRepository communityComplaintRepository, IMapper mapper) : IRequestHandler<GetComplainedCommunitiesRequest, PagedResponse<GetComplainedCommunitiesResponse>>
{
    public async Task<PagedResponse<GetComplainedCommunitiesResponse>> Handle(GetComplainedCommunitiesRequest request, CancellationToken cancellationToken)
    {
        var pageIndex = request.PageIndex - 1;
        var complainedSpecification = new GetAllComplainCommunitiesSpecification(request.CommunityId, pageIndex, request.PageSize, "Community");
        var communityComplaints = communityComplaintRepository.GetAll(complainedSpecification).ToList();
        var count = communityComplaintRepository.Count(complainedSpecification);

        var ids = communityComplaints.Select(communityComplaint => communityComplaint.AccountId).ToList();
        var accountSummaries = await IdentityGrpcClient.GetAccountsSummary(ids, cancellationToken);

        var result = mapper.Map<List<GetComplainedCommunitiesResponse>>(communityComplaints).ToList();
  
        result.ForEach(x =>
        {
            var account = accountSummaries.Accounts.ToList().Find(a => a.AccountId == x.AccountId.ToString());
            if (account == null)
            {
                throw new AccountNotFoundException(ErrorMessages.AccountNotFound);
            }
        
            x.UserName = account.UserName;
        });

        var response = new PagedResponse<GetComplainedCommunitiesResponse>(result, count, request.PageIndex, request.PageSize);

        return response;
    }
}