using Content.API.Data.Entities;
using Content.API.Enums;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Content.API.Specifications.Newsletters;

public sealed class GetNewsletterByEmailSpecification : BaseSpecification<Newsletter>
{
    public GetNewsletterByEmailSpecification(string email, NewsletterModuleType moduleType, params string[] includes)
    {
        Criteria = newsletter => newsletter.Email == email && newsletter.ModuleType == moduleType;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}