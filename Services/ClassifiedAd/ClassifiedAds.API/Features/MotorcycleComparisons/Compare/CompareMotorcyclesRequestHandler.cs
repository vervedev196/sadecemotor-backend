using AutoMapper;
using ClassifiedAds.API.Constants;
using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.API.Extensions;
using ClassifiedAds.Data.Relational.Enums;
using ClassifiedAds.Data.Relational.Specifications.MetadataForms;
using ClassifiedAds.Data.Relational.Specifications.MetadataTypeGroups;
using ClassifiedAds.Data.Relational.Specifications.MotorcycleComparisonRatings;
using ClassifiedAds.Data.Relational.Specifications.MotorcycleComparisons;
using ClassifiedAds.Data.Relational.Specifications.Motorcycles;
using MediatR;
using Polly;
using SadeceMotor.Shared.Models;
using Polly.Retry;

namespace ClassifiedAds.API.Features.MotorcycleComparisons.Compare;

public class CompareMotorcyclesRequestHandler(
    IMotorcycleComparisonRepository motorcycleComparisonRepository,
    IMotorcycleComparisonRatingRepository motorcycleComparisonRatingRepository,
    IMetadataTypeGroupRepository metadataTypeGroupRepository,
    IMotorcycleRepository motorcycleRepository,
    IMapper mapper) : IRequestHandler<CompareMotorcyclesRequest, Response<CompareMotorcyclesResponse>>
{
    public async Task<Response<CompareMotorcyclesResponse>> Handle(CompareMotorcyclesRequest request, CancellationToken cancellationToken)
    {
        var motorcyclesSpecification = new GetMotorcyclesSpecification(request.MotorcycleIds, request.MotorcycleSlugs,
            "Brand",
            "BrandModel",
            "MotorcycleEditorReviews",
            "MetadataTypeValues",
            "MetadataTypeValues.MetadataType",
            "MetadataTypeValues.MetadataType.MetadataTypeGroup",
            "MetadataTypeValues.MetadataValue",
            "BrandModel.VehicleType"
        );
        var motorcycles = motorcycleRepository.GetAll(motorcyclesSpecification).ToList();
        var requestedMotorcycleCount = request.MotorcycleIds?.Count > 0 ? request.MotorcycleIds.Count : request.MotorcycleSlugs!.Count;

        if (motorcycles.Count != requestedMotorcycleCount)
        {
            throw new MotorcycleNotFoundException(ErrorMessages.MotorcycleNotFound);
        }

        var comparisonMotorcycleIds = request.MotorcycleSlugs.Count > 0 ? SetCompareMotorcycleIds(request, motorcycles) : request.MotorcycleIds;
        
        var pipeline = new ResiliencePipelineBuilder()
            .AddRetry(new RetryStrategyOptions
            {
                //ShouldHandle = new PredicateBuilder().Handle<UniqueConstraint>(),
                MaxRetryAttempts = 3,
                Delay = TimeSpan.FromMilliseconds(500),
            })
            .Build();
        
        var comparison = await pipeline.ExecuteAsync(async _ =>
        {
            var comparisonSpecification = new GetComparisonByMotorcycleIdsSpecification(comparisonMotorcycleIds[0], comparisonMotorcycleIds[1], "MotorcycleComparisonRatings");
            var comparison = motorcycleComparisonRepository.Get(comparisonSpecification);

            if (comparison == null)
            {
                var comparisonModel = new MotorcycleComparison(comparisonMotorcycleIds[0], comparisonMotorcycleIds[1], request.CreatedBy);
                motorcycleComparisonRepository.Add(comparisonModel);
                await motorcycleComparisonRepository.SaveAsync(cancellationToken);

                comparison = motorcycleComparisonRepository.Get(comparisonSpecification);
            }
            
            return comparison;
        }, cancellationToken);
        
        var motorcyclesResponse = new List<MotorcycleResponse>();

        foreach (var motorcycleId in comparisonMotorcycleIds)
        {
            var matchedMotorcycle = motorcycles.Find(f => f.MotorcycleId == motorcycleId);
            var motorcycleMapping = mapper.Map<MotorcycleResponse>(matchedMotorcycle);
            motorcyclesResponse.Add(motorcycleMapping);
        }

        //TODO: Daha iyi nasıl yapılabilir?
        var motorcycleOne = motorcyclesResponse!.Find(f => f.MotorcycleId == comparison.MotorcycleOneId);
        var motorcycleTwo = motorcyclesResponse!.Find(f => f.MotorcycleId == comparison.MotorcycleTwoId);
        motorcycleOne.VoteCount = comparison.MotorcycleOneRateCount;
        motorcycleOne.Rate = CalculateMotorcycleOneRateCount(comparison);
        motorcycleTwo.VoteCount = comparison.MotorcycleTwoRateCount;
        motorcycleTwo.Rate = CalculateMotorcycleTwoRateCount(comparison);

        foreach (var motorcycle in motorcycles)
        {
            motorcyclesResponse.Find(f => f.MotorcycleId == motorcycle.MotorcycleId).MetadataGroup = motorcycle.MetadataTypeValues
                .GroupBy(g => g.MetadataType.MetadataTypeGroup.Name)
                .Select(s => new MotorcycleMetadataGroupResponse(s.Key, s.Select(ss => new MotorcycleMetadataResponse(ss.MetadataType.Name, ss.MetadataValue.Value)).ToList()))
                .ToList();
        }

        var result = new CompareMotorcyclesResponse();
        result.Motorcycles = motorcyclesResponse;
        result.ShareUrl = ShareUrlExtensions.GetMotorcycleCompareShareUrl(motorcyclesResponse.Select(s => s.MotorcycleId).ToList());

        var accountRatingSpecification = new GetComparisonRatingByAccountSpecification(comparison.MotorcycleComparisonId, request.AccountId);
        var accountRating = motorcycleComparisonRatingRepository.Get(accountRatingSpecification);
        if (accountRating != null)
        {
            result.VotedMotorcycleId = accountRating.MotorcycleId;
        }

        var metadataGroupsSpecification = new GetMetadataTypeGroupsByFormType(CategoryType.Motorcycle, MetadataFormType.Comparison, "MetadataTypes.MetadataForms");
        var metadataGroups = metadataTypeGroupRepository.GetAll(metadataGroupsSpecification).ToList();
        
        var metadataList = metadataGroups.OrderBy(group => group.Order)
            .Select(metadataGroup => new CompareMetadataList
            {
                GroupName = metadataGroup.Name, 
                Metadata = metadataGroup.MetadataTypes.OrderBy(type => type.MetadataForms.FirstOrDefault()?.Order)
                    .Select(p => p.Name)
                    .ToList()
            }).ToList();


        result.MetadataList = metadataList;

        return new Response<CompareMotorcyclesResponse>(result);
    }

    private static List<Guid> SetCompareMotorcycleIds(CompareMotorcyclesRequest request, List<Motorcycle> motorcycles)
    {
        return request.MotorcycleSlugs!.Select(slug => motorcycles.FirstOrDefault(f => f.Slug == slug)!.MotorcycleId).ToList();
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