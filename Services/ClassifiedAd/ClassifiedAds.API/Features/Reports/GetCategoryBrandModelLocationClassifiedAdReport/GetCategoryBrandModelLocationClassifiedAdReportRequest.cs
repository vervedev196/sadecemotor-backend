using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.Reports.GetCategoryBrandModelLocationClassifiedAdReport;

public class GetCategoryBrandModelLocationClassifiedAdReportRequest(Guid? categoryId, Guid? brandId, Guid? modelId, Guid? cityId) : IRequest<Response<List<GetCategoryBrandModelLocationClassifiedAdReportResponse>>>
{
    public Guid? CategoryId { get; set; } = categoryId;
    public Guid? BrandId { get; set; } = brandId;
    public Guid? ModelId { get; set; } = modelId;
    public Guid? CityId { get; set; } = cityId;
}