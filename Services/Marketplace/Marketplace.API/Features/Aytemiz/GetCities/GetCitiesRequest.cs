using MediatR;
using SadeceMotor.Shared.Models;

namespace Marketplace.API.Features.Aytemiz.GetCities;

public class GetCitiesRequest :  IRequest<Response<List<GetCitiesResponse>>>
{
    
}