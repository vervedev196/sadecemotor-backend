using ClassifiedAds.BackgroundJobs.Interfaces;
using ClassifiedAds.Data.Relational;
using ClassifiedAds.Data.Relational.Enums;
using Microsoft.EntityFrameworkCore;

namespace ClassifiedAds.BackgroundJobs.Workers;

public class MenuPreparerWorkerService(
    ApplicationDbContext context,
    ILogger<MenuPreparerWorkerService> logger) : IWorkerService
{
    public async Task Execute()
    {
        //var menus = await context.Menus.Include(i => i.MenuItems).ToListAsync();
        var categories = await context.Categories.Include(i =>  i.ParentCategory).Include(i => i.Brands).ThenInclude(ti => ti.Models).AsNoTracking()
            .ToListAsync();
        var brands = categories.SelectMany(s => s.Brands).ToList();
        var brandModels = brands.SelectMany(s => s.Models).ToList();
/*
        foreach (var menu in menus)
        {
            foreach (var menuItem in menu.MenuItems)
            {
                if (menuItem.RelatedData == MenuItemRelatedDataType.Category)
                {
                    var categoryId = categories.FirstOrDefault(i => i.ParentCategoryId != null ? ($"{i.ParentCategory.Slug}/{i.Slug}" == menuItem.Url || i.Slug == menuItem.Url): i.Slug == menuItem.Url)?.CategoryId;
                    if (categoryId == null)
                    {
                        var a = 5;
                    }
                    if (categoryId != null) menuItem.SetRelatedData(categoryId.Value);
                }
                else if (menuItem.RelatedData == MenuItemRelatedDataType.Brand)
                {
                    if (menuItem.Url == "falcon-motosiklet")
                    {
                        var a= 4;
                    }
                    var url = menuItem.Url;
                    if (menuItem.Url.Contains("/"))
                    {
                        var x = menuItem.Url.Split("/");
                        url = x[1];
                    }
                    var brandId = brands.FirstOrDefault(i => $"{i.Slug}-{i.Category.Slug}" == url)?.BrandId;

                    if (brandId == null)
                    {
                        var a = 5;
                    }
                    if (brandId != null) menuItem.SetRelatedData(brandId.Value);
                }
                else if (menuItem.RelatedData == MenuItemRelatedDataType.BrandModel)
                {
                    var url = menuItem.Url;
                    if (menuItem.Url.Contains("/"))
                    {
                        var x = menuItem.Url.Split("/");
                        url = x[1];
                    }
                    var modelId = brandModels
                        .FirstOrDefault(i => $"{i.Brand.Slug}-{i.Slug}-{i.Brand.Category.Slug}" == url)
                        ?.BrandModelId;
                    if (modelId == null)
                    {
                        var a = 5;
                    }
                    if (modelId != null) menuItem.SetRelatedData(modelId.Value);
                }

                context.MenuItems.Update(menuItem);
            }
        }

        await context.SaveChangesAsync();


        logger.LogInformation("MenuPreparerWorkerService id sync executed");
*/

        var classifiedAds = await context.ClassifiedAds.Where(w => w.Status == ClassifiedAdStatusType.Active)
            .Select(s =>
                new
                {
                    s.CategoryId,
                    s.BrandId,
                    s.BrandModelId
                }
            ).ToListAsync();
        
        var menusEx = await context.Menus.Include(i => i.MenuItems).ToListAsync();

        foreach (var m in menusEx)
        {
            foreach (var i in m.MenuItems)
            {
                if (i.RelatedData == MenuItemRelatedDataType.Category && i.RelatedDataId != Guid.Empty)
                {
                    var category = categories.FirstOrDefault(c => c.CategoryId == i.RelatedDataId);
                    if (category.ParentCategoryId == null && i.Menu.MenuPosition == MenuPositionType.HeaderIconCategory)
                    {
                        var categoryIds = categories.Where(c => c.ParentCategoryId == category.CategoryId).Select(s => s.CategoryId).ToList();
                        var cCount = classifiedAds.Count(c => categoryIds.Contains(c.CategoryId));
                        i.SetRelationCount(cCount);
                        context.MenuItems.Update(i);
                    }
                    else
                    {
                        var cCount = classifiedAds.Count(c => c.CategoryId == i.RelatedDataId);
                        i.SetRelationCount(cCount);
                        context.MenuItems.Update(i);
                    }
                   
                }
                else if (i.RelatedData == MenuItemRelatedDataType.Brand && i.RelatedDataId != Guid.Empty)
                {
                    var cCount = classifiedAds.Count(c => c.BrandId == i.RelatedDataId);
                    i.SetRelationCount(cCount);
                    context.MenuItems.Update(i);
                }
                else if (i.RelatedData == MenuItemRelatedDataType.BrandModel && i.RelatedDataId != Guid.Empty)
                {
                    var cCount = classifiedAds.Count(c => c.BrandModelId == i.RelatedDataId);
                    i.SetRelationCount(cCount);
                    context.MenuItems.Update(i);
                }
            }
        }

        await context.SaveChangesAsync();
    }
}