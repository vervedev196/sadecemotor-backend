using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Models;

namespace Social.API.Features.Comments.Create;

public class CreatePostCommentRequest : IRequest<Response<CreatePostCommentResponse>>
{
    [JsonIgnore] public Guid AccountId { get; set; }
    [JsonIgnore] public Guid PostId { get; set; }
    [JsonIgnore] public Guid? ParentCommentId { get; set; }
    public string Message { get; set; }
    [JsonIgnore] public string? CreatedBy { get; set; }
}