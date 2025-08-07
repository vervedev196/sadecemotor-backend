using AutoMapper;
using ClassifiedAds.API.Constants;
using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.Relational.Specifications.BrandModels;
using ClassifiedAds.Data.Relational.Specifications.Motorcycles;
using MediatR;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.Motorcycles.Create;

public class CreateMotorcycleRequestHandler(
    IMotorcycleRepository motorcycleRepository,
    IBrandModelRepository brandModelRepository,
    IMapper mapper)
    : IRequestHandler<CreateMotorcycleRequest, Response<CreateMotorcycleResponse>>
{
    public async Task<Response<CreateMotorcycleResponse>> Handle(CreateMotorcycleRequest request,
        CancellationToken cancellationToken)
    {
        var checkMotorcycleIfExistSpecification =
            new CheckMotorcycleIfExistSpecification(request.BrandId, request.BrandModelId);
        var checkMotorcycle = motorcycleRepository.Any(checkMotorcycleIfExistSpecification);

        if (checkMotorcycle)
        {
            throw new MotorcyclesAlreadyExistException(ErrorMessages.MotorcycleAlreadyExist);
        }

        var getBrandModelByIdSpecification = new GetBrandModelByIdSpecification(request.BrandModelId, "Brand");
        var brandModel = brandModelRepository.Get(getBrandModelByIdSpecification);

        if (brandModel.BrandId != request.BrandId)
        {
            throw new MotorcyclesAlreadyExistException(ErrorMessages.InvalidBrandAndBrandModelInformation);
        }

        var motorcycle = new Motorcycle(request.Name, request.BrandId, request.BrandModelId, request.CreatedBy,
            $"{brandModel.Brand.Name.GenerateSlug()}-{brandModel.Name.GenerateSlug()}");

        motorcycleRepository.Add(motorcycle);
        await motorcycleRepository.SaveAsync(cancellationToken);

        var result = mapper.Map<CreateMotorcycleResponse>(motorcycle);
        var response = new Response<CreateMotorcycleResponse>(result);

        return response;
    }
}