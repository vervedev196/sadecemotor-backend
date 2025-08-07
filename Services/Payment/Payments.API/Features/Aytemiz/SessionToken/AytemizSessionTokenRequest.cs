using MediatR;
using SadeceMotor.Shared.Models;

namespace Payments.API.Features.Aytemiz.SessionToken;

public class AytemizSessionTokenRequest(Guid userId) : IRequest<Response<AytemizSessionTokenResponse>>
{
    public Guid UserId { get; set; } = userId;
    public decimal Amount { get; set; }
}