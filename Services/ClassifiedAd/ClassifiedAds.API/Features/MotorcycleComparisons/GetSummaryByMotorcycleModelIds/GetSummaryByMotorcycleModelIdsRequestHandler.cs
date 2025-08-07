using AutoMapper;
using ClassifiedAds.API.Constants;
using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.Relational.Specifications.MotorcycleComparisonRatings;
using ClassifiedAds.Data.Relational.Specifications.MotorcycleComparisons;
using ClassifiedAds.Data.Relational.Specifications.Motorcycles;
using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.MotorcycleComparisons.GetSummaryByMotorcycleModelIds;

public class GetSummaryByMotorcycleModelIdsRequestHandler(
    IMotorcycleComparisonRepository motorcycleComparisonRepository,
    IMotorcycleComparisonRatingRepository motorcycleComparisonRatingRepository,
    IMotorcycleRepository motorcycleRepository,
    IMapper mapper)
    : IRequestHandler<GetSummaryByMotorcycleModelIdsRequest, Response<GetSummaryByMotorcycleModelIdsResponse>>
{
    public async Task<Response<GetSummaryByMotorcycleModelIdsResponse>> Handle(
        GetSummaryByMotorcycleModelIdsRequest request, CancellationToken cancellationToken)
    {
        var motorcyclesSpecification =
            new GetMotorcyclesByModelIdsSpecification(request.MotorcycleModelIds, "Brand", "BrandModel");
        var motorcycles = motorcycleRepository.GetAll(motorcyclesSpecification).ToList();

        if (motorcycles.Count != request.MotorcycleModelIds.Count)
        {
            throw new MotorcycleNotFoundException(ErrorMessages.MotorcycleNotFound);
        }
        
        motorcycles = request.MotorcycleModelIds.Join(motorcycles, o => o, n => n.BrandModelId, (o, n) => n).ToList();

        var motorcyclesResponse = mapper.Map<List<GetSummaryByMotorcyclesResponse>>(motorcycles);
        var result = new GetSummaryByMotorcycleModelIdsResponse()
        {
            Motorcycles = motorcyclesResponse
        };

        if (motorcycles.Count > 1)
        {
            var comparisonSpecification = new GetComparisonByMotorcycleIdsSpecification(motorcycles[0].MotorcycleId,
                motorcycles[1].MotorcycleId, "MotorcycleComparisonRatings");
            var comparison = motorcycleComparisonRepository.Get(comparisonSpecification);

            if (comparison == null)
            {
                var comparisonModel =
                    new MotorcycleComparison(motorcycles[0].MotorcycleId, motorcycles[1].MotorcycleId,
                        request.CreatedBy);
                motorcycleComparisonRepository.Add(comparisonModel);
                await motorcycleComparisonRepository.SaveAsync(cancellationToken);

                comparison = motorcycleComparisonRepository.Get(comparisonSpecification);
            }

            result.Id = comparison.MotorcycleComparisonId;

            //TODO: Daha iyi nasıl yapılabilir? => 2 tabloya böleceğiz refactor olacak burası.
            var motorcycleOne = result.Motorcycles.FirstOrDefault(f => f.MotorcycleId == comparison.MotorcycleOneId);
            var motorcycleTwo = result.Motorcycles.FirstOrDefault(f => f.MotorcycleId == comparison.MotorcycleTwoId);
            motorcycleOne.VoteCount = comparison.MotorcycleOneRateCount;
            motorcycleOne.Rate = CalculateMotorcycleOneRateCount(comparison);
            motorcycleTwo.VoteCount = comparison.MotorcycleTwoRateCount;
            motorcycleTwo.Rate = CalculateMotorcycleTwoRateCount(comparison);

            var accountRatingSpecification =
                new GetComparisonRatingByAccountSpecification(comparison.MotorcycleComparisonId, request.AccountId);
            var accountRating = motorcycleComparisonRatingRepository.Get(accountRatingSpecification);
            if (accountRating != null)
            {
                result.VotedMotorcycleId = accountRating.MotorcycleId;
            }
        }

        return new Response<GetSummaryByMotorcycleModelIdsResponse>(result);
    }

    private int CalculateMotorcycleTwoRateCount(MotorcycleComparison s)
    {
        if (s.MotorcycleOneRateCount + s.MotorcycleTwoRateCount > 0)
        {
            return Convert.ToInt32(Math.Round(
                s.MotorcycleTwoRateCount * 5.0d /
                (s.MotorcycleOneRateCount + s.MotorcycleTwoRateCount), 1));
        }

        return 0;
    }

    private int CalculateMotorcycleOneRateCount(MotorcycleComparison s)
    {
        if (s.MotorcycleOneRateCount + s.MotorcycleTwoRateCount > 0)
        {
            return Convert.ToInt32(Math.Round(
                s.MotorcycleOneRateCount * 5.0d /
                (s.MotorcycleOneRateCount + s.MotorcycleTwoRateCount), 1));
        }

        return 0;
    }
}