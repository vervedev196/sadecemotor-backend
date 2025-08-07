using Content.API.Data.ValueObjects;
using SadeceMotor.Shared.EntityFramework.Abstractions;
using SadeceMotor.Shared.Extensions;

namespace Content.API.Data.Entities;

public class BlogCategory : Entity
{
    public Guid BlogCategoryId { get; protected set; }
    public Guid? ParentBlogCategoryId { get; protected set; }
    public string Name { get; protected set; }
    public string Slug { get; protected set; }
    public string? ImageUrl { get; protected set; }

    public virtual BlogCategory ParentBlogCategory { get; protected set; }
    public virtual ICollection<BlogCategory> ChildBlogCategories { get; protected set; }
    public virtual ICollection<BlogContent> BlogContents { get; protected set; }

    private BlogCategory()
    {
    }

    public BlogCategory(string name, Guid? parentBlogCategoryId, string createdBy)
    {
        BlogCategoryId = Guid.NewGuid();
        Name = name;
        ParentBlogCategoryId = parentBlogCategoryId;
        Slug = name.GenerateSlug();

        CreatedBy = createdBy;
        CreatedUtc = DateTime.UtcNow;
    }

    public void Update(string name, Guid? parentBlogCategoryId, string modifiedBy = null)
    {
        Name = name;
        Slug = name.GenerateSlug();
        ParentBlogCategoryId = parentBlogCategoryId;

        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }
}