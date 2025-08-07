using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.AcceleratePackagePrices.GetAll;

public class GetAllAcceleratePackagePricesRequest(Guid categoryId) : IRequest<Response<List<GetAllAcceleratePackagePricesResponse>>>
{
    public Guid CategoryId { get;} = categoryId;
}