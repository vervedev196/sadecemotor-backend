using Content.API.Data.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Content.API.Specifications.AuthorApplications;

public sealed class GetAuthorApplicationByEmailSpecification : BaseSpecification<AuthorApplication>
{
    public GetAuthorApplicationByEmailSpecification(string email, params string[] includes)
    {
        Criteria = application => application.Email == email;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}