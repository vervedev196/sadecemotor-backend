using Content.API.Data.Entities;
using LinqKit;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Content.API.Specifications.ContentPages;

public sealed class GetAllContentPageSpecification : BaseSpecification<ContentPage>
{
    public GetAllContentPageSpecification(int pageIndex, int pageSize)
    {
        Criteria = PredicateBuilder.New<ContentPage>(true);

        ApplyPaging(pageIndex, pageSize);
    }
}