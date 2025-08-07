using Content.API.Enums;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.BlogContents.GetContentOfDay;

public class GetContentOfDayRequest : IRequest<Response<GetContentOfDayResponse>>
{
}