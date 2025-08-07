using MediatR;
using Newtonsoft.Json;

namespace Social.API.Features.Communities.ChangeProfileImage;

public class ChangeCommunityImageRequest : IRequest
{
    [JsonIgnore] public Guid CommunityId { get; set; }
    public string ImageUrl { get; set; }
    public string? CroppedImageUrl { get; set; } 
    public ChangeCommunityImageType ImageType { get; set; }
    [JsonIgnore] public Guid AccountId { get; set; } 
    [JsonIgnore] public string? ModifiedBy { get; set; }
}

public enum ChangeCommunityImageType
{
    Logo,
    Cover
}