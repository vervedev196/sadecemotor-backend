using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.Menus.HomeMenu;

public class HomeMenuRequest : IRequest<Response<HomeMenuResponse>>
{
}