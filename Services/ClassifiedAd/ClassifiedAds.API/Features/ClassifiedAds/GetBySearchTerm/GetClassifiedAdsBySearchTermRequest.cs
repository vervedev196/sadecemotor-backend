using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.ClassifiedAds.GetBySearchTerm;

public class GetClassifiedAdsBySearchTermRequest(string searchTerm,Guid? accountId) : IRequest<Response<List<GetClassifiedAdsBySearchTermResponse>>>
{
    public string SearchTerm { get; } = searchTerm;

    public Guid? AccountId { get; } = accountId;
}