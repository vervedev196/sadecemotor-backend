using Content.API.Data.Entities;
using LinqKit;
using Microsoft.EntityFrameworkCore;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Content.API.Specifications.Persons;

public sealed class GetAllPersonsSpecification : BaseSpecification<Person>
{
    public GetAllPersonsSpecification(string? searchTerm, int pageIndex, int pageSize, params string[] includes)
    {
        Criteria = PredicateBuilder.New<Person>(true);

        if (!string.IsNullOrEmpty(searchTerm))
        {
            Criteria = Criteria.And(person => EF.Functions.ILike(person.Name, $"%{searchTerm}%"));
        }

        ApplyPaging(pageIndex, pageSize);
        ApplyOrderBy(person => person.Name);
    }
}