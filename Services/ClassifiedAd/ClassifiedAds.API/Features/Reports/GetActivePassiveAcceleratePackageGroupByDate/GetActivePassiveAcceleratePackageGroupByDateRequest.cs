using ClassifiedAds.Data.Relational.Enums;
using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.Reports.GetActivePassiveAcceleratePackageGroupByDate;

public class GetActivePassiveAcceleratePackageGroupByDateRequest(DateGroupType dateGroup, DateTime? startDate, DateTime? endDate) : IRequest<Response<List<GetActivePassiveAcceleratePackageGroupByDateResponse>>>
{
    public DateTime? StartDate { get; set; } = startDate;
    public DateTime? EndDate { get; set; } = endDate;
    public DateGroupType DateGroup { get; set; } = dateGroup;
}