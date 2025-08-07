using Content.API.Data.Entities;
using SadeceMotor.Shared.Interfaces;

namespace Content.API.Data.Interfaces;

public interface IBlogContentRepository : IGenericRepository<BlogContent>
{
    Task<List<string>> GetBlogSlugs();
    Task<Dictionary<string, List<string>>> GetBlogImagesSlugs();
}