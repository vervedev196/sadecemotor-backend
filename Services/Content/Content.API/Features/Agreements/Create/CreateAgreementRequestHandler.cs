using AutoMapper;
using Content.API.Data.Entities;
using Content.API.Data.Interfaces;
using Content.API.Exceptions;
using Content.API.Specifications.Agreements;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.Agreements.Create;

public class CreateAgreementRequestHandler(IAgreementRepository agreementRepository, IMapper mapper)
    : IRequestHandler<CreateAgreementRequest, Response<CreateAgreementResponse>>
{
    public async Task<Response<CreateAgreementResponse>> Handle(CreateAgreementRequest request,
        CancellationToken cancellationToken)
    {
        var hasAgreementTypeSpecification = new GetAgreementByAgreementTypeSpecification(request.AgreementType);
        var hasAgreementType = agreementRepository.Any(hasAgreementTypeSpecification);
        
        if (hasAgreementType)
        {
            throw new AgreementTypeAlreadyExistException("Agreement Type Already Exist");
        }
            
        var agreementModel = new Agreement(request.AgreementType, request.Title, request.CreatedBy);
        agreementRepository.Add(agreementModel);
        await agreementRepository.SaveAsync(cancellationToken);

        var result = mapper.Map<CreateAgreementResponse>(agreementModel);
        var response = new Response<CreateAgreementResponse>(result);

        return response;
    }
}

//Bu handler sadece ilk veri kaydı için hazırlanmıştır - panelde karşılığı olmayacak.