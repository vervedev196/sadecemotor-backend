using Content.API.Data.Entities;
using Content.API.Enums;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Content.API.Specifications.ContentPages;

public sealed class GetActiveContentPageByType : BaseSpecification<ContentPage>
{
    public GetActiveContentPageByType(ContentPageType pageType)
    {
        Criteria = page => page.PageType == pageType && page.Status == ContentPageStatusType.Active;

        ApplyNoTrack(true);
    }
}