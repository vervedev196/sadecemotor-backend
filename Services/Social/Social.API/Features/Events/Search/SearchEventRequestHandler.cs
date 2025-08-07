using AutoMapper;
using MediatR;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;
using Social.API.Features.Events.SearchEvents;
using Social.Data.ElasticSearch.Interfaces;

namespace Social.API.Features.Events.Search;

public class SearchEventRequestHandler(IElasticEventRepository elasticEventRepository, IMapper mapper) : IRequestHandler<SearchEventRequest, PagedResponse<SearchEventResponse>>
{
    public async Task<PagedResponse<SearchEventResponse>> Handle(SearchEventRequest request, CancellationToken cancellationToken)
    {
        var pageIndex = request.PageIndex - 1;
        var eventsResponse = await elasticEventRepository.Search(request.Keyword, pageIndex, request.PageSize, cancellationToken);
        var events = eventsResponse.Hits.Select(hit => hit.Source);

        var result = mapper.Map<List<SearchEventResponse>>(events);
        foreach (var @event in result)
        {
            @event.MembersCount = @event.AccountEvents.Count;
            if (request.AccountId != Guid.Empty)
            {
                @event.Joined = @event.AccountEvents.Exists(account => account.AccountId == request.AccountId);
            }
            @event.Avatars = @event.AccountEvents.Where(account => !string.IsNullOrWhiteSpace(account.ProfilePicture))
                .Select(account => account.ProfilePicture?.ToAbsoluteUrl())
                .ToList();
            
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
        
        var response = new PagedResponse<SearchEventResponse>(result, (int)eventsResponse.Total, request.PageIndex, request.PageSize);
        return response;
    }
}