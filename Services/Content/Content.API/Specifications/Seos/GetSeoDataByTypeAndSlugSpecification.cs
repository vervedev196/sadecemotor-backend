using Content.API.Data.Entities;
using Content.API.Enums;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Content.API.Specifications.Seos;

public sealed class GetSeoDataByTypeAndSlugSpecification : BaseSpecification<SeoData>
{
    public GetSeoDataByTypeAndSlugSpecification(SeoDataType dataType, string slug, params string[] includes)
    {
        Criteria = seo => seo.SeoDataType == dataType && seo.Slug == slug;

        ApplyNoTrack(true);

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}