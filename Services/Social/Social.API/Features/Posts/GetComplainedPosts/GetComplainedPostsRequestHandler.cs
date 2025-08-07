using AutoMapper;
using MediatR;
using SadeceMotor.Shared.Models;
using SadeceMotor.Shared.Services;
using Social.API.Constants;
using Social.API.Exceptions;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.Posts;

namespace Social.API.Features.Posts.GetComplainedPosts;

public class GetComplainedPostsRequestHandler(IPostComplainRepository postComplainRepository, IMapper mapper) : IRequestHandler<GetComplainedPostsRequest, PagedResponse<GetComplainedPostsResponse>>
{
    public async Task<PagedResponse<GetComplainedPostsResponse>> Handle(GetComplainedPostsRequest request, CancellationToken cancellationToken)
    {
        var pageIndex = request.PageIndex - 1;
        var complainedSpecification = new GetAllComplainedPostsSpecification(pageIndex, request.PageSize, "Post");
        var postComplaints = postComplainRepository.GetAll(complainedSpecification).ToList();
        var count = postComplainRepository.Count(complainedSpecification);

        var ids = postComplaints.Select(communityComplaint => communityComplaint.AccountId).ToList();
        var accountSummaries = await IdentityGrpcClient.GetAccountsSummary(ids, cancellationToken);

        var result = mapper.Map<List<GetComplainedPostsResponse>>(postComplaints).ToList();

        result.ForEach(x =>
        {
            var account = accountSummaries.Accounts.FirstOrDefault(a => a.AccountId == x.AccountId.ToString());
            if (account == null)
            {
                throw new AccountNotFoundException(ErrorMessages.AccountNotFound);
            }
        
            x.UserName = account.UserName;
        });

        var response = new PagedResponse<GetComplainedPostsResponse>(result, count, request.PageIndex, request.PageSize);

        return response;
    }
}