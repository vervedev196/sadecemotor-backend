using AutoMapper;
using MediatR;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;
using Social.Data.ElasticSearch.Interfaces;

namespace Social.API.Features.Events.Calendar;

public class EventCalendarRequestHandler(IElasticEventRepository elasticEventRepository, IMapper mapper) : IRequestHandler<EventCalendarRequest, Response<List<EventCalendarResponse>>>
{
    public async Task<Response<List<EventCalendarResponse>>> Handle(EventCalendarRequest request, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var eventsResponse = await elasticEventRepository.GetEventByDate(now, cancellationToken);
        var events = eventsResponse.Hits.Select(hit => hit.Source);

        var result = mapper.Map<List<EventCalendarResponse>>(events);
        var response = new Response<List<EventCalendarResponse>>(result);

        foreach (var @event in result)
        {
            @event.Joined = @event.AccountEvents.Exists(account => account.AccountId == request.AccountId);
            @event.ImageUrl = @event.ImageUrl?.ToAbsoluteUrl();
            
            var owner = @event.AccountEvents.FirstOrDefault(p => p.AccountId == @event.OwnerId);
            if (owner != null)
            {
                @event.Owner = new EventCalendarResponseOwner
                {
                    AccountId = owner.AccountId,
                    AccountFullName = owner.FullName,
                    ProfilePictureUrl = owner.ProfilePicture?.ToAbsoluteUrl(),
                    UserName = owner.Username
                };
            }
        }
        
        return response;
    }
}