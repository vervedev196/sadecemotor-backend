using Content.API.Data.Entities;
using Content.API.Data.Interfaces;
using Microsoft.EntityFrameworkCore;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Content.API.Data.Repositories;

public class BlogCategoryRepository(ApplicationDbContext dbContext) : GenericRepository<ApplicationDbContext, BlogCategory>(dbContext), IBlogCategoryRepository
{
    public Task<List<string>> GetBlogCategorySlugs()
    {
        return dbContext.BlogCategories.Select(s => s.Slug).ToListAsync();
    }

    public Task<Dictionary<string, List<string>>> GetBlogCategoryImageSlugs()
    {
        return dbContext.BlogCategories.Where(w => w.ImageUrl != null)
            .ToDictionaryAsync(s => s.Slug, s => new List<string>(){ s.ImageUrl });
    }
}