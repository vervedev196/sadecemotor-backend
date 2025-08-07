using FluentValidation;

namespace Content.API.Features.BlogCategories.GetAll;

public class GetAllBlogCategoriesRequestValidator : AbstractValidator<GetAllBlogCategoriesRequest>
{
    public GetAllBlogCategoriesRequestValidator()
    {
    }
}