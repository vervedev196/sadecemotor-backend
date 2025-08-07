using Identity.Data.Relational.Entities;
using LinqKit;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Identity.Data.Relational.Specifications.Accounts;

public sealed class GetAllAccountsSpecification : BaseSpecification<Account>
{
    public GetAllAccountsSpecification(int pageIndex = 0, int pageSize = 10, params string[] includes)
    {
        Criteria = PredicateBuilder.New<Account>(true);
        
        ApplyPaging(pageIndex, pageSize);
        ApplyNoTrack(true);
        ApplyOrderByDescending(account => account.CreatedUtc);
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
    
    public GetAllAccountsSpecification(params string[] includes)
    {
        Criteria = PredicateBuilder.New<Account>(true);
        
        ApplyNoTrack(true);
        ApplyOrderByDescending(account => account.CreatedUtc);
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
    
    public GetAllAccountsSpecification(string searchKey, params string[] includes)
    {
        Criteria = PredicateBuilder.New<Account>(true);
        
        string lowerSearchKey = searchKey.ToLower();
        Criteria = Criteria.And(a =>
            (a.FirstName + " " + a.LastName).ToLower().Contains(lowerSearchKey) || 
            a.FirstName.ToLower().Contains(lowerSearchKey) ||
            a.LastName.ToLower().Contains(lowerSearchKey) ||
            a.Email.ToLower() == lowerSearchKey ||
            a.UserName.ToLower() == lowerSearchKey
        );
        
        ApplyNoTrack(true);
        ApplyOrderByDescending(account => account.CreatedUtc);
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}