using Content.API.Data.Entities;
using Content.API.Enums;
using LinqKit;
using Microsoft.EntityFrameworkCore;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Content.API.Specifications.BlogContents;

public sealed class SearchBlogContentsSpecification : BaseSpecification<BlogContent>
{
    public SearchBlogContentsSpecification(string? searchTerm, Guid? categoryId, BlogContentStatusType? status, Guid? authorId, int pageIndex, int pageSize, params string[] includes)
    {
        Criteria = PredicateBuilder.New<BlogContent>(true);

        if (searchTerm != null)
        {
            Criteria = Criteria.And(blogContent => EF.Functions.ILike(blogContent.Title, $"%{searchTerm}%"));
        }

        if (status != null)
        {
            Criteria = Criteria.And(blogContent => blogContent.ContentStatus == status);
        }

        if (categoryId != null)
        {
            Criteria = Criteria.And(blogContent => blogContent.BlogCategoryId == categoryId);
        }

        if (authorId != null)
        {
            Criteria = Criteria.And(blogContent => blogContent.AuthorId == authorId);
        }

        ApplyPaging(pageIndex, pageSize);
        ApplyNoTrack(true);

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}