using Content.API.Data.Entities;
using Content.API.Data.Interfaces;
using Microsoft.EntityFrameworkCore;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Content.API.Data.Repositories;

public class BlogContentRepository(ApplicationDbContext dbContext) : GenericRepository<ApplicationDbContext, BlogContent>(dbContext), IBlogContentRepository
{
    public Task<List<string>> GetBlogSlugs()
    {
        return dbContext.BlogContents.Select(s => s.Slug).ToListAsync();
    }

    public Task<Dictionary<string, List<string>>> GetBlogImagesSlugs()
    {
        return dbContext.BlogContents.ToDictionaryAsync(s => s.Slug, s => new List<string>(){ s.CoverImageUrl, s.ThumbnailImageUrl });
    }
}