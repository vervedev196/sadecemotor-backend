using ClassifiedAds.Data.Relational.Enums;
using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.Categories.PopularCategories;

public class PopularCategoriesRequest(CategoryType categoryType) : IRequest<Response<List<PopularCategoriesResponse>>>
{
    public CategoryType CategoryType { get; } = categoryType;
}