using ClassifiedAds.API.Constants;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.Relational.Specifications.Motorcycles;
using MediatR;

namespace ClassifiedAds.API.Features.Motorcycles.Delete;

public class DeleteMotorcycleRequestHandler(IMotorcycleRepository motorcycleRepository)
    : IRequestHandler<DeleteMotorcycleRequest>
{
    public async Task Handle(DeleteMotorcycleRequest request, CancellationToken cancellationToken)
    {
        var motorcycleSpecification = new GetMotorcycleByIdSpecification(request.Id);
        var motorcycle = motorcycleRepository.Get(motorcycleSpecification);

        if (motorcycle == null)
        {
            throw new MotorcycleNotFoundException(ErrorMessages.MotorcycleNotFound);
        }

        motorcycle.Delete(request.DeletedBy);

        motorcycleRepository.Update(motorcycle);
        await motorcycleRepository.SaveAsync(cancellationToken);
    }
}