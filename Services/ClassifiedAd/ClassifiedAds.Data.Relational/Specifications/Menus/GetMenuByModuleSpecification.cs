using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Enums;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.Menus;

public sealed class GetMenuByModuleSpecification : BaseSpecification<Menu>
{
    public GetMenuByModuleSpecification(MenuModuleType menuModule)
    {
        Criteria = x => x.MenuModule == menuModule;

        AddInclude(i => i.MenuItems.Where(w => w.RelationCount > 0));
    }
}