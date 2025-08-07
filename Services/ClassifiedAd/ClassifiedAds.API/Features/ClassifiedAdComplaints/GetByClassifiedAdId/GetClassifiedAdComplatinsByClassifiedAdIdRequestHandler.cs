using AutoMapper;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAdComplaints;
using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.ClassifiedAdComplaints.GetByClassifiedAdId;

public class GetClassifiedAdComplatinsByClassifiedAdIdRequestHandler(IClassifiedAdComplaintRepository classifiedAdComplaintRepository, IMapper mapper) : IRequestHandler<GetClassifiedAdComplatinsByClassifiedAdIdRequest, PagedResponse<GetClassifiedAdComplatinsByClassifiedAdIdResponse>>
{
    public Task<PagedResponse<GetClassifiedAdComplatinsByClassifiedAdIdResponse>> Handle(GetClassifiedAdComplatinsByClassifiedAdIdRequest request, CancellationToken cancellationToken)
    {
        var pageIndex = request.PageIndex - 1;
        var getClassifiedAdComplaintsByClassifiedAdIdSpecification = new GetClassifiedAdComplaintsByClassifiedAdIdSpecification(request.ClassifiedAdId, pageIndex, request.PageSize);
        var complaints = classifiedAdComplaintRepository.GetAll(getClassifiedAdComplaintsByClassifiedAdIdSpecification);
        var count = classifiedAdComplaintRepository.Count(getClassifiedAdComplaintsByClassifiedAdIdSpecification);

        var result = mapper.Map<List<GetClassifiedAdComplatinsByClassifiedAdIdResponse>>(complaints);
        var response = new PagedResponse<GetClassifiedAdComplatinsByClassifiedAdIdResponse>(result, count, request.PageIndex, request.PageSize);

        return Task.FromResult(response);
    }
}