using MediatR;
using SadeceMotor.Shared.Models;

namespace Social.API.Features.Accounts.GetMyListings;

public class GetMyListingsRequest(Guid accountId) : IRequest<Response<List<GetMyListingsResponse>>>
{
    public Guid AccountId { get; } = accountId;
}