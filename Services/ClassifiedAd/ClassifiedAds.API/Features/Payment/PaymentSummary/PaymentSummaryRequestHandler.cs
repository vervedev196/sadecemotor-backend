using AutoMapper;
using ClassifiedAds.API.Constants;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.ValueObjects;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAds;
using Grpc.Net.Client;
using MediatR;
using Microsoft.FeatureManagement;
using SadeceMotor.Shared.Constants;
using SadeceMotor.Shared.Models;
using SadeceMotor.Shared.Protos;

namespace ClassifiedAds.API.Features.Payment.PaymentSummary;

public class PaymentSummaryRequestHandler(IClassifiedAdRepository classifiedAdRepository, IMapper mapper, IFeatureManager featureManager) : IRequestHandler<PaymentSummaryRequest, Response<PaymentSummaryResponse>>
{
    public async Task<Response<PaymentSummaryResponse>> Handle(PaymentSummaryRequest request, CancellationToken cancellationToken)
    {
        if(await featureManager.IsEnabledAsync("EnableAcceleratePackages") == false)
        {
            return new Response<PaymentSummaryResponse>();
        }   
        
        var classifiedAdSpecification = new GetClassifiedAdByIdSpecification(request.ClassifiedAdId,
            "AdAcceleratePackages",
            "AdAcceleratePackages.AcceleratePackagePrice",
            "AdAcceleratePackages.AcceleratePackagePrice.AcceleratePackage"
        );
        var classifiedAd = classifiedAdRepository.Get(classifiedAdSpecification);

        if (classifiedAd == null)
        {
            throw new ClassifiedAdNotFoundException(ErrorMessages.ClassifiedAdNotFound);
        }
        
        var result = mapper.Map<PaymentSummaryResponse>(classifiedAd);
        
        result.TotalAmount = result.Items != null ? new Money(result.Items.Sum(s => s.Price.Amount)) : new Money(0);
        
        var response = new Response<PaymentSummaryResponse>(result);
        return response;
    }
}