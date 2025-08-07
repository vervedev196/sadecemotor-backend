using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Models;

namespace Social.API.Features.Events.CreateComment;

public class CreateEventPostCommentRequest : IRequest<Response<CreateEventPostCommentResponse>>
{
    [JsonIgnore] public Guid AccountId { get; set; }
    [JsonIgnore] public Guid EventId { get; set; }
    [JsonIgnore] public Guid EventPostId { get; set; }
    [JsonIgnore] public Guid? ParentCommentId { get; set; }
    [JsonIgnore] public string? CreatedBy { get; set; }
    public string Message { get; set; }
}