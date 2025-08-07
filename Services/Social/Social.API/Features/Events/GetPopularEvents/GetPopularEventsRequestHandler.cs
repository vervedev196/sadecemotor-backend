using AutoMapper;
using MediatR;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;
using Social.Data.ElasticSearch.Interfaces;

namespace Social.API.Features.Events.GetPopularEvents;

public class GetPopularEventsRequestHandler(IElasticEventRepository elasticEventRepository, IMapper mapper) : IRequestHandler<GetPopularEventsRequest, PagedResponse<GetPopularEventsResponse>>
{
    public async Task<PagedResponse<GetPopularEventsResponse>> Handle(GetPopularEventsRequest request, CancellationToken cancellationToken)
    {
        var pageIndex = request.PageIndex - 1;
        var eventsResponse = await elasticEventRepository.GetPopularEvents(request.SortType, pageIndex, request.PageSize, cancellationToken);
        var events = eventsResponse.Hits?.Select(@event => @event.Source).ToList();

        var result = mapper.Map<List<GetPopularEventsResponse>>(events);
        foreach (var @event in result)
        {
            if (!(@event.AccountEvents?.Count > 0))
            {
                continue;
            }

            @event.Joined = @event.AccountEvents.Exists(account => account.AccountId == request.AccountId);
            @event.TotalMembers = @event.AccountEvents.Count;
            @event.ImageUrl = @event.ImageUrl?.ToAbsoluteUrl();
            @event.JoinedMembers = @event.AccountEvents.Take(5).Select(account => new GetPopularEventsResponseJoinedMembers
            {
                AccountFullName = account.FullName,
                AccountId = account.AccountId,
                ProfilePictureUrl = account.ProfilePicture?.ToAbsoluteUrl(),
                UserName = account.Username
            }).ToList();
            
            var owner = @event.AccountEvents.FirstOrDefault(p => p.AccountId == @event.OwnerId);
            if (owner != null)
            {
                @event.Owner = new GetPopulerEventsResponseOwner
                {
                    AccountId = owner.AccountId,
                    AccountFullName = owner.FullName,
                    ProfilePictureUrl = owner.ProfilePicture?.ToAbsoluteUrl(),
                    UserName = owner.Username
                };
            }
        }

        var response = new PagedResponse<GetPopularEventsResponse>(result, (int)eventsResponse.Total, request.PageIndex, request.PageSize);

        return response;
    }
}