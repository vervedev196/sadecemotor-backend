using AutoMapper;
using MediatR;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;
using Social.Data.ElasticSearch.Interfaces;

namespace Social.API.Features.Events.JoinedEvents;

public class JoinedEventRequestHandler(IElasticEventRepository elasticEventRepository, IMapper mapper) : IRequestHandler<JoinedEventRequest, PagedResponse<JoinedEventResponse>>
{
    public async Task<PagedResponse<JoinedEventResponse>> Handle(JoinedEventRequest request, CancellationToken cancellationToken)
    {
        var pageIndex = request.PageIndex - 1;
        var eventsResponse = await elasticEventRepository.GetJoinedEvents(request.AccountId, pageIndex, request.PageSize, cancellationToken);
        var events = eventsResponse.Hits?.Select(@event => @event.Source).ToList();

        var result = mapper.Map<List<JoinedEventResponse>>(events);
        
        foreach (var @event in result)
        {
            var owner = @event.AccountEvents.FirstOrDefault(p => p.AccountId == @event.OwnerId);
            if (owner != null)
            {
                @event.Owner = new JoinedEventResponseOwner
                {
                    AccountId = owner.AccountId,
                    AccountFullName = owner.FullName,
                    ProfilePictureUrl = owner.ProfilePicture?.ToAbsoluteUrl(),
                    UserName = owner.Username
                };
            }
        }
        
        var response = new PagedResponse<JoinedEventResponse>(result, (int)eventsResponse.Total, request.PageIndex, request.PageSize);
        return response;
    }
}