using Content.API.Enums;
using MediatR;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.Seos.GetByTypeAndSlug;

public class GetSeoDataByTypeAndSlugRequest(SeoDataType seoDataType, string slug) : IRequest<Response<GetSeoDataByTypeAndSlugResponse>>, ICacheableRequest
{
    public SeoDataType DataType { get; set; } = seoDataType;
    public string Slug { get; set; } = slug;

    public bool Bypassed { get; } = false;
    public string Key { get; } = $"seoData:{(int)seoDataType}:{slug}";
    public TimeSpan? Expiration { get; set; } = TimeSpan.FromMinutes(60);
    public TimeSpan? AbsoluteExpirationRelativeToNow { get; }
}