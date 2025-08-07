using AutoMapper;
using ClassifiedAds.Data.Relational.Interfaces;
using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.Reports.GetCategoryBrandModelLocationClassifiedAdReport;

public class GetCategoryBrandModelLocationClassifiedAdReportRequestHandler(IClassifiedAdRepository classifiedAdRepository, IMapper mapper) : IRequestHandler<GetCategoryBrandModelLocationClassifiedAdReportRequest, Response<List<GetCategoryBrandModelLocationClassifiedAdReportResponse>>>
{
    public Task<Response<List<GetCategoryBrandModelLocationClassifiedAdReportResponse>>> Handle(GetCategoryBrandModelLocationClassifiedAdReportRequest request, CancellationToken cancellationToken)
    {
        var groupedResult = classifiedAdRepository.GetCategoryBrandModelLocationClassifiedAdGroupCount(request.CategoryId, request.BrandId, request.ModelId, request.CityId);

        var result = mapper.Map<List<GetCategoryBrandModelLocationClassifiedAdReportResponse>>(groupedResult);
        var response = new Response<List<GetCategoryBrandModelLocationClassifiedAdReportResponse>>(result);

        return Task.FromResult(response);
    }
}