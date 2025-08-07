using Content.API.Data.Entities;
using Content.API.Enums;
using LinqKit;
using Microsoft.EntityFrameworkCore;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Content.API.Specifications.ContactForms;

public sealed class GetAllContactFormsSpecification : BaseSpecification<ContactForm>
{
    public GetAllContactFormsSpecification(string? searchTerm, ContactFormType? type ,ContactFormStatusType? status, int pageIndex, int pageSize, params string[] includes)
    {
        Criteria = PredicateBuilder.New<ContactForm>(true);
        if (!string.IsNullOrEmpty(searchTerm))
        {
            Criteria = Criteria.And(form =>
                EF.Functions.ILike(form.Title, $"%{searchTerm}%") ||
                EF.Functions.ILike(form.Email, $"%{searchTerm}%") ||
                EF.Functions.ILike(string.Concat(form.Name, " ", form.Surname), $"%{searchTerm}%")
            );
        }

        if (status.HasValue)
        {
            Criteria = Criteria.And(form => form.Status == status.Value);
        }

        if(type.HasValue)
        {
            Criteria = Criteria.And(form => form.Type == type.Value);
        }

        ApplyPaging(pageIndex, pageSize);
        ApplyOrderByDescending(form => form.ContactDate);
        ApplyNoTrack(true);

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}