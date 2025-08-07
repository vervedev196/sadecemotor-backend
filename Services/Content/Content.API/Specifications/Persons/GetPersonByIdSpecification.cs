using Content.API.Data.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Content.API.Specifications.Persons;

public sealed class GetPersonByIdSpecification : BaseSpecification<Person>
{
    public GetPersonByIdSpecification(Guid id, params string[] includes)
    {
        Criteria = person => person.PersonId == id;
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}