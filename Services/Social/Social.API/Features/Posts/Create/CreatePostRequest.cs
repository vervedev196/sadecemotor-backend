using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Models;
using Social.Data.Relational.Enums;

namespace Social.API.Features.Posts.Create;

public class CreatePostRequest : IRequest<Response<CreatePostResponse>>
{
    [JsonIgnore] public Guid AccountId { get; set; }
    [JsonIgnore] public string? CreatedBy { get; set; }
    public string Content { get; set; }
    public List<Guid>? Communities { get; set; }
    public List<string>? Medias { get; set; }
    public CreatePostRequestClassified? Listing { get; set; }
    public PostShareType ShareType { get; set; }
}

public class CreatePostRequestClassified
{
    public Guid? Id { get; set; }
    public int? ClassifiedAdNumber { get; set; }
    public string? Slug { get; set; }
    public string? Url { get; set; }
    public string? Title { get; set; }
    public decimal? Price { get; set; }
    public string? Currency { get; set; }
    public List<string>? Images { get; set; }
    public List<string>? Tags { get; set; }
}