using AutoMapper;
using ClassifiedAds.API.Constants;
using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.Relational.Specifications.Brands;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAds;
using MediatR;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.ClassifiedAdComplaints.Create;

public class CreateClassifiedAdComplaintRequestHandler(IClassifiedAdRepository classifiedAdRepository, IClassifiedAdComplaintRepository classifiedAdComplaintRepository, IStorage storage, IMapper mapper) : IRequestHandler<CreateClassifiedAdComplaintRequest, Response<CreateClassifiedAdComplaintResponse>>
{
    public async Task<Response<CreateClassifiedAdComplaintResponse>> Handle(CreateClassifiedAdComplaintRequest request, CancellationToken cancellationToken)
    {
        var classifiedAdSpecification = new GetClassifiedAdByIdSpecification(request.ClassifiedAdId);
        var classifiedAd = classifiedAdRepository.Any(classifiedAdSpecification);
        if (!classifiedAd)
        {
            throw new ClassifiedAdNotFoundException(ErrorMessages.ClassifiedAdNotFound);
        }

        if (!ClassifiedAdComplaintConstants.ComplaintReasons.ContainsKey(request.ReasonTypeId))
        {
            throw new ClassifiedAdComplaintReasonTypeNotFoundException(ErrorMessages.ClassifiedAdComplaintReasonTypeNotFound);
        }
        
        var existingComplaintSpecification = new GetClassifiedAdComplaintByUserAndTypeSpecification(request.ClassifiedAdId, request.ReasonTypeId, request.CreatedBy);
        var existingComplaint = classifiedAdComplaintRepository.Any(existingComplaintSpecification);
        if (existingComplaint)
        {
            throw new DuplicateClassifiedAdComplaintException(ErrorMessages.DuplicateClassifiedAdComplaint);
        }

        var classifiedAdComplaint =
            new ClassifiedAdComplaint(request.ClassifiedAdId, request.ReasonTypeId, request.Reason, request.CreatedBy);
        classifiedAdComplaintRepository.Add(classifiedAdComplaint);
        await classifiedAdComplaintRepository.SaveAsync(cancellationToken);

        var result = mapper.Map<CreateClassifiedAdComplaintResponse>(classifiedAdComplaint);
        var response = new Response<CreateClassifiedAdComplaintResponse>(result);
        return response;
    }
}