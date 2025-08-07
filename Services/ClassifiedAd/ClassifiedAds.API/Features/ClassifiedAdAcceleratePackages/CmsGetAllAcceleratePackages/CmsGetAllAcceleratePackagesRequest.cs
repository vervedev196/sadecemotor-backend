using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.ClassifiedAdAcceleratePackages.CmsGetAllAcceleratePackages;

public class CmsGetAllAcceleratePackagesRequest : IRequest<Response<List<CmsGetAllAcceleratePackagesResponse>>>
{
}