using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Models;

namespace Social.API.Features.Communities.CreatePost;

public class CreateCommunityPostRequest : IRequest<Response<CreateCommunityPostResponse>>
{
    [JsonIgnore] public Guid AccountId { get; set; }
    [JsonIgnore] public Guid CommunityId { get; set; }
    [JsonIgnore] public string? CreatedBy { get; set; }
    public string? Content { get; set; }
    public List<string>? Medias { get; set; }
    public CreateCommunityPostRequestClassified? Listing { get; set; }
}

public class CreateCommunityPostRequestClassified
{
    public Guid? Id { get; set; }
    public int? ClassifiedAdNumber { get; set; }
    public string? Title { get; set; }
    public decimal? Price { get; set; }
    public string? Currency { get; set; }
    public List<string>? Images { get; set; }
    public List<string>? Tags { get; set; }
    public string? Slug { get; set; }
    public string? Url { get; set; }
}