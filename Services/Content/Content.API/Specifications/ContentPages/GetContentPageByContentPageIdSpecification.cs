using Content.API.Data.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Content.API.Specifications.ContentPages;

public sealed class GetContentPageByContentPageIdSpecification : BaseSpecification<ContentPage>
{
    public GetContentPageByContentPageIdSpecification(Guid contentPageId)
    {
        Criteria = page => page.ContentPageId == contentPageId;
    }
}