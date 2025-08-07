using MediatR;
using SadeceMotor.Shared.Models;

namespace Marketplace.API.Features.Cities.GetAll;

public class GetAllCitiesRequest : IRequest<Response<List<GetAllCitiesResponse>>>
{
}