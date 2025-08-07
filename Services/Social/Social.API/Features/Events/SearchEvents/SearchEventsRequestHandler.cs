using AutoMapper;
using MediatR;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;
using Social.Data.ElasticSearch.Entities;
using Social.Data.ElasticSearch.Interfaces;

namespace Social.API.Features.Events.SearchEvents;

public class SearchEventsRequestHandler(IElasticEventRepository elasticEventRepository, IMapper mapper) : IRequestHandler<SearchEventsRequest, PagedResponse<SearchEventsResponse>>
{
    public async Task<PagedResponse<SearchEventsResponse>> Handle(SearchEventsRequest request, CancellationToken cancellationToken)
    {
        var pageIndex = request.PageIndex - 1;
        var eventsResponse = await elasticEventRepository.SearchEvents(request.FilterType, request.Keyword, pageIndex, request.PageSize, cancellationToken);
        var events = eventsResponse.Hits?.Select(@event => @event.Source).ToList();

        if (events != null)
        {
            foreach (var hit in eventsResponse.Hits)
            {
                if (!hit.InnerHits.Values.Any())
                {
                    continue;
                }

                foreach (var innerHitsResult in hit.InnerHits.Values)
                {
                    var eventPosts = innerHitsResult.Hits.Hits.Select(p => p.Source.As<EventPost>());

                    var id = Guid.Parse(hit.Id);
                    var @event = events.Find(e => e.Id == id);
                    if (@event == null)
                    {
                        continue;
                    }

                    @event.EventPosts = eventPosts.ToList();
                }
            }
        }

        var result = mapper.Map<List<SearchEventsResponse>>(events);
        foreach (var @event in result)
        {
            if (!(@event.AccountEvents?.Count > 0))
            {
                continue;
            }

            @event.Joined = @event.AccountEvents.Exists(account => account.AccountId == request.AccountId);
            @event.TotalMembers = @event.AccountEvents.Count;
            @event.ImageUrl = @event.ImageUrl?.ToAbsoluteUrl();
            @event.JoinedMembers = @event.AccountEvents.Take(5).Select(account => new SearchEventsResponseJoinedMembers
            {
                AccountFullName = account.FullName,
                AccountId = account.AccountId,
                ProfilePictureUrl = account.ProfilePicture?.ToAbsoluteUrl(),
                UserName = account.Username
            }).ToList();

            var owner = @event.AccountEvents.FirstOrDefault(p => p.AccountId == @event.OwnerId);
            if (owner != null)
            {
                @event.Owner = new SearchEventsResponseOwner
                {
                    AccountId = owner.AccountId,
                    AccountFullName = owner.FullName,
                    ProfilePictureUrl = owner.ProfilePicture?.ToAbsoluteUrl(),
                    UserName = owner.Username
                };
            }
        }

        var response = new PagedResponse<SearchEventsResponse>(result, (int)eventsResponse.Total, request.PageIndex, request.PageSize);

        return response;
    }
}