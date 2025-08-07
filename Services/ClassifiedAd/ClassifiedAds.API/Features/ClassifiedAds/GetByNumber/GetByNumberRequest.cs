using MediatR;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.ClassifiedAds.GetByNumber;

public class GetByNumberRequest(int number, Guid accountId) : IRequest<Response<GetByNumberResponse>>
{
    public int ClassifiedAdNumber { get; } = number;
    public Guid AccountId { get; } = accountId;
}