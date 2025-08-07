using MediatR;
using SadeceMotor.Shared.Constants;
using SadeceMotor.Shared.Models;
using Social.API.Constants;
using Social.API.Exceptions;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.Communities;

namespace Social.API.Features.Communities.Dashboard;

public class GetDashboardRequestHandler(ICommunityRepository communityRepository) : IRequestHandler<GetDashboardRequest, Response<GetDashboardResponse>>
{
    public Task<Response<GetDashboardResponse>> Handle(GetDashboardRequest request, CancellationToken cancellationToken)
    {
        if (!request.RoleName.Contains(RoleNames.SuperAdmin))
        {
            throw new ForbiddenException(ErrorMessages.Forbidden);
        }

        var totalCountSpecification = new GetDashboardSpecification();
        var totalCount = communityRepository.Count(totalCountSpecification);

        var thisWeekCountSpecification = new GetDashboardSpecification(weeksAgo: 0);
        var thisWeekCount = communityRepository.Count(thisWeekCountSpecification);

        var lastWeekCountSpecification = new GetDashboardSpecification(weeksAgo: 1);
        var lastWeekCount = communityRepository.Count(lastWeekCountSpecification);

        var weekPercentage = 100;
        if (lastWeekCount > 0)
        {
            weekPercentage = (int)Math.Round(((double)(thisWeekCount - lastWeekCount) / lastWeekCount) * 100);
        }

        var response = new Response<GetDashboardResponse>(new GetDashboardResponse
        {
            TotalCount = totalCount,
            WeekCount = thisWeekCount,
            WeekPercentage = weekPercentage
        });

        return Task.FromResult(response);
    }
}