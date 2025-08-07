using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Models;

namespace Social.API.Features.Events.Complain;

public class ComplainEventRequest : IRequest<Response<ComplainEventResponse>>
{
    [JsonIgnore] public Guid AccountId { get; set; }
    [JsonIgnore] public Guid EventId { get; set; }
    public string Reason { get; set; }
    [JsonIgnore] public string? CreatedBy { get; set; }
}