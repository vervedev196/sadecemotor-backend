using MediatR;
using Newtonsoft.Json;

namespace Social.API.Features.Communities.RemoveImage;

public class RemoveCommunityImageRequest(Guid communityId, string modifiedBy, RemoveCommunityImageType communityImageType) : IRequest
{
    [JsonIgnore] public Guid CommunityId { get; set; } = communityId;
    [JsonIgnore] public string ModifiedBy { get; set; } = modifiedBy;
    public RemoveCommunityImageType CommunityImageType { get; } = communityImageType;
}

public enum RemoveCommunityImageType
{
    Logo,
    Cover
}