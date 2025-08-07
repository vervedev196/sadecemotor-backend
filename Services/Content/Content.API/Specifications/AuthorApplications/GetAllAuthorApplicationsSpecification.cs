using Content.API.Data.Entities;
using Content.API.Enums;
using LinqKit;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Content.API.Specifications.AuthorApplications;

public sealed class GetAllAuthorApplicationsSpecification : BaseSpecification<AuthorApplication>
{
    public GetAllAuthorApplicationsSpecification(string? email, AuthorApplicationType? status, DateTime? startDate, DateTime? endDate, int pageIndex, int pageSize, params string[] includes)
    {
        Criteria = PredicateBuilder.New<AuthorApplication>(true);
        
        if(email != null)
        {
            Criteria = Criteria.And(application => application.Email == email);
        }
        
        if(status != null)
        {
            Criteria = Criteria.And(application => application.Status == status);
        }

        if (startDate != null)
        {
            Criteria = Criteria.And(application => application.CreatedUtc.Date >= startDate.Value.Date.ToUniversalTime());            
        }
        
        if (endDate != null)
        {
            Criteria = Criteria.And(application => application.CreatedUtc.Date <= endDate.Value.Date.ToUniversalTime());            
        }
        
        ApplyPaging(pageIndex, pageSize);
        ApplyOrderByDescending(o => o.ApplicationDate);
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}