using MediatR;
using SadeceMotor.Shared.Models;

namespace Payments.API.Features.Aytemiz.QueryCard;

public class AytemizQueryCardRequest(Guid userId) : IRequest<Response<AytemizQueryCardResponse>>
{
    public Guid UserId { get; set; } = userId;
}