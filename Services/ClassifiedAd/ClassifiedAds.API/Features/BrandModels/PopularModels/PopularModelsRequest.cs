using ClassifiedAds.Data.Relational.Enums;
using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.BrandModels.PopularModels;

public class PopularModelsRequest(CategoryType categoryType, Guid? brandId) : IRequest<Response<List<PopularModelsResponse>>>
{
    public CategoryType CategoryType { get; } = categoryType;
    public Guid? BrandId { get; } = brandId;
}