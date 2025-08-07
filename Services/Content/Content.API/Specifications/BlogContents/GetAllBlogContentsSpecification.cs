using Content.API.Data.Entities;
using Content.API.Enums;
using LinqKit;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Content.API.Specifications.BlogContents;

public sealed class GetAllBlogContentsSpecification : BaseSpecification<BlogContent>
{
    public GetAllBlogContentsSpecification(params string[] includes)
    {
        Criteria = blogContent => blogContent.ContentStatus == BlogContentStatusType.Active;
        
        ApplyNoTrack(true);
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }

    public GetAllBlogContentsSpecification(Guid? categoryId, string? categorySlug, ContentOrderType order, Guid? referenceContentId, params string[] includes)
    {
        Criteria = blogContent => blogContent.ContentStatus == BlogContentStatusType.Active; 

        if (categoryId != null)
        {
            Criteria = Criteria.And(blogContent => blogContent.BlogCategoryId == categoryId);
        }
        
        if(categorySlug != null)
        {
            Criteria = Criteria.And(blogContent => blogContent.BlogCategory.Slug == categorySlug);
        }
        
        if (referenceContentId != null)
        {
            Criteria = Criteria.And(blogContent => blogContent.BlogContentId != referenceContentId);
        }

        ApplyNoTrack(true);
        
        switch (order)
        {
            case ContentOrderType.Newest:
                ApplyOrderByDescending(blogContent => blogContent.CreatedUtc);
                break;
            case ContentOrderType.Oldest:
                ApplyOrderBy(blogContent => blogContent.CreatedUtc);
                break;
            case ContentOrderType.MostRead:
                ApplyOrderByDescending(blogContent => blogContent.ViewCount);
                break;
        }
        
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}

public sealed class GetTodayBlogContentSpecification : BaseSpecification<BlogContent>
{
    public GetTodayBlogContentSpecification(params string[] includes)
    {
        Criteria = content => content.IsContentOfDay;
        
        ApplyNoTrack(true);

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}