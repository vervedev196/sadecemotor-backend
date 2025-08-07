using LinqKit;
using SadeceMotor.Shared.EntityFramework.Abstractions;
using Social.Data.Relational.Entities;

namespace Social.Data.Relational.Specifications.Posts;

public sealed class GetAllComplainedPostsSpecification : BaseSpecification<PostComplain>
{
    public GetAllComplainedPostsSpecification(int pageIndex, int pageSize, params string[] includes)
    {
        Criteria = PredicateBuilder.New<PostComplain>(true);

        ApplyNoTrack(true);
        ApplyOrderByDescending(p => p.CreatedUtc);
        ApplyPaging(pageIndex, pageSize);
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}