using FluentValidation;

namespace ClassifiedAds.API.Features.Categories.GetAll;

public class GetAllCategoriesRequestValidator : AbstractValidator<GetAllCategoriesRequest>
{
    public GetAllCategoriesRequestValidator()
    {
    }
}