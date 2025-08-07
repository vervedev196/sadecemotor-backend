using ClassifiedAds.Data.Relational.Enums;
using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.ClassifiedAdFilters.GetAll;

public class GetClassifiedAdFiltersByTypeRequest(ClassifiedAdFilterType filterType) : IRequest<Response<List<GetClassifiedAdFiltersByTypeResponse>>>
{
    public ClassifiedAdFilterType FilterType { get; set; }
}