using Content.API.Data.Entities;
using SadeceMotor.Shared.Interfaces;

namespace Content.API.Data.Interfaces;

public interface IBlogCategoryRepository : IGenericRepository<BlogCategory>
{
    Task<List<string>> GetBlogCategorySlugs();
    Task<Dictionary<string, List<string>>> GetBlogCategoryImageSlugs();
}