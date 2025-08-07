using AutoMapper;
using MediatR;
using SadeceMotor.Shared.Models;
using SadeceMotor.Shared.Services;
using Social.API.Constants;
using Social.API.Exceptions;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.Events;

namespace Social.API.Features.Events.GetComplainedEvents;

public class GetComplainedEventsRequestHandler(IEventComplainRepository eventComplainRepository, IMapper mapper) : IRequestHandler<GetComplainedEventsRequest, PagedResponse<GetComplainedEventsResponse>>
{
    public async Task<PagedResponse<GetComplainedEventsResponse>> Handle(GetComplainedEventsRequest request, CancellationToken cancellationToken)
    {
        var pageIndex = request.PageIndex - 1;
        var complainedSpecification = new GetAllComplainedEventsSpecification(request.EventId, pageIndex, request.PageSize, "Event");
        var eventComplaints = eventComplainRepository.GetAll(complainedSpecification).ToList();
        var count = eventComplainRepository.Count(complainedSpecification);

        var ids = eventComplaints.Select(eventComplaint => eventComplaint.AccountId).ToList();
        var accountSummaries = await IdentityGrpcClient.GetAccountsSummary(ids, cancellationToken);

        var result = mapper.Map<List<GetComplainedEventsResponse>>(eventComplaints).ToList();
  
        result.ForEach(x =>
        {
            var account = accountSummaries.Accounts.ToList().Find(a => a.AccountId == x.AccountId.ToString());
            if (account == null)
            {
                throw new AccountNotFoundException(ErrorMessages.AccountNotFound);
            }
        
            x.UserName = account.UserName;
        });

        var response = new PagedResponse<GetComplainedEventsResponse>(result, count, request.PageIndex, request.PageSize);

        return response;
    }
}