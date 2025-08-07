using ClassifiedAds.API.Constants;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.Relational.Specifications.BrandModels;
using ClassifiedAds.Data.Relational.Specifications.Motorcycles;
using MediatR;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Interfaces;

namespace ClassifiedAds.API.Features.Motorcycles.Update;

public class UpdateMotorcycleRequestHandler(
    IMotorcycleRepository motorcycleRepository,
    IBrandModelRepository brandModelRepository,
    IStorage storage)
    : IRequestHandler<UpdateMotorcycleRequest>
{
    public async Task Handle(UpdateMotorcycleRequest request, CancellationToken cancellationToken)
    {
        var motorcycleSpecification = new GetMotorcycleByIdSpecification(request.MotorcycleId);
        var motorcycle = motorcycleRepository.Get(motorcycleSpecification);

        if (motorcycle == null)
        {
            throw new MotorcycleNotFoundException(ErrorMessages.MotorcycleNotFound);
        }


        var getBrandModelByIdSpecification = new GetBrandModelByIdSpecification(request.BrandModelId, "Brand");
        var brandModel = brandModelRepository.Get(getBrandModelByIdSpecification);

        if (brandModel.BrandId != request.BrandId)
        {
            throw new MotorcyclesAlreadyExistException(ErrorMessages.InvalidBrandAndBrandModelInformation);
        }

        motorcycle.Update(request.Name, request.BrandId, request.BrandModelId, request.ModifiedBy,
            $"{brandModel.Brand.Name.GenerateSlug()}-{brandModel.Name.GenerateSlug()}");

        motorcycleRepository.Update(motorcycle);
        await motorcycleRepository.SaveAsync(cancellationToken);
    }
}