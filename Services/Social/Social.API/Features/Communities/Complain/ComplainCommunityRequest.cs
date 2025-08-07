using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Models;

namespace Social.API.Features.Communities.Complain;

public class ComplainCommunityRequest : IRequest<Response<ComplainCommunityResponse>>
{
    [JsonIgnore] public Guid AccountId { get; set; }
    [JsonIgnore] public Guid CommunityId { get; set; }
    public string Reason { get; set; }
    [JsonIgnore] public string? CreatedBy { get; set; }
}