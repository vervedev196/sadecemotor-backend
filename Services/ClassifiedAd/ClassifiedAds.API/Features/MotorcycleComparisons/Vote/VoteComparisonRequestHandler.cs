using ClassifiedAds.API.Constants;
using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.Relational.Specifications.BrandModels;
using ClassifiedAds.Data.Relational.Specifications.MotorcycleComparisonRatings;
using ClassifiedAds.Data.Relational.Specifications.MotorcycleComparisons;
using MediatR;
using SadeceMotor.Shared.Interfaces;

namespace ClassifiedAds.API.Features.MotorcycleComparisons.Vote;

public class VoteComparisonRequestHandler(IMotorcycleComparisonRepository motorcycleComparisonRepository, IMotorcycleComparisonRatingRepository motorcycleComparisonRatingRepository) : IRequestHandler<VoteComparisonRequest>
{
    public async Task Handle(VoteComparisonRequest request, CancellationToken cancellationToken)
    {
        var motorcycleComparisonSpecification = new GetComparisonByIdSpecification(request.MotorcycleComparisonId);
        var motorcycleComparison = motorcycleComparisonRepository.Get(motorcycleComparisonSpecification);

        if (motorcycleComparison == null)
        {
            throw new MotorcycleComparisonNotFoundException(ErrorMessages.MotorcycleComparisonNotFound);
        }

        if(motorcycleComparison.MotorcycleOneId != request.MotorcycleId && motorcycleComparison.MotorcycleTwoId != request.MotorcycleId)
        {
            throw new MotorcycleNotFoundException(ErrorMessages.MotorcycleNotFound);
        }
        
        var ratingSpecification = new GetComparisonRatingByAccountSpecification(request.MotorcycleComparisonId, request.VotingId);
        var anyOldRating = motorcycleComparisonRatingRepository.Any(ratingSpecification);

        if (anyOldRating)
        {
            throw new MotorcycleComparisonRatingAlreadyExistsException(ErrorMessages
                .MotorcycleComparisonRatingAlreadyExists);
        }

        motorcycleComparison.IncraseMotorcycleRate(request.MotorcycleId);
        motorcycleComparisonRepository.Update(motorcycleComparison);
        await motorcycleComparisonRepository.SaveAsync(cancellationToken);

        var motorcycleComparisonRating = new MotorcycleComparisonRating(motorcycleComparison.MotorcycleComparisonId,
            request.MotorcycleId, request.VotingId);
        motorcycleComparisonRatingRepository.Add(motorcycleComparisonRating);
        await motorcycleComparisonRatingRepository.SaveAsync(cancellationToken);
    }
}