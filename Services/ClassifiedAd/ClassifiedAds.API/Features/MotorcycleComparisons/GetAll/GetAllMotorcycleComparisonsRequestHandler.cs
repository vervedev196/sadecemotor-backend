using AutoMapper;
using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Specifications.Cities;
using ClassifiedAds.Data.Relational.Specifications.MotorcycleComparisons;
using MediatR;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.MotorcycleComparisons.GetAll;

public class GetAllMotorcycleComparisonsRequestHandler(IMotorcycleComparisonRepository motorcycleComparisonRepository, IMapper mapper) : IRequestHandler<GetAllMotorcycleComparisonsRequest, PagedResponse<GetAllMotorcycleComparisonsResponse>>
{
    public Task<PagedResponse<GetAllMotorcycleComparisonsResponse>> Handle(GetAllMotorcycleComparisonsRequest request, CancellationToken cancellationToken)
    {
        //TODO: DB yapısı düzeltilmeli @ali
        var motorcycleComparisonsSpecification = new GetAllComparisonSpecification(request.PageIndex - 1, request.PageSize, "MotorcycleOne.Brand", "MotorcycleOne.BrandModel", "MotorcycleTwo.Brand", "MotorcycleTwo.BrandModel");
        var motorcycleComparisons = motorcycleComparisonRepository.GetAll(motorcycleComparisonsSpecification).ToList();
        var count = motorcycleComparisonRepository.Count(motorcycleComparisonsSpecification);

        var result = motorcycleComparisons.Select(s => new GetAllMotorcycleComparisonsResponse()
        {
            Id = s.MotorcycleComparisonId,
            Slug = $"{s.MotorcycleOne.Slug}-vs-{s.MotorcycleTwo.Slug}",
            Motorcycles = new List<GetAllMotorcycleComparisonsMotorcycleResponse>()
            {
                new GetAllMotorcycleComparisonsMotorcycleResponse()
                {
                    MotorcycleId = s.MotorcycleOne.MotorcycleId,
                    Brand = s.MotorcycleOne.Brand.Name,
                    BrandImageUrl = s.MotorcycleOne.Brand.ImageUrl.ToAbsoluteUrl(),
                    Model = s.MotorcycleOne.BrandModel.Name,
                    BrandModelId = s.MotorcycleOne.BrandModel.BrandModelId,
                    ImageUrl = s.MotorcycleOne.BrandModel.ImageUrl.ToAbsoluteUrl(),
                    Rate = CalculateMotorcycleOneRateCount(s),
                    VoteCount = s.MotorcycleOneRateCount
                },
                new GetAllMotorcycleComparisonsMotorcycleResponse()
                {
                    MotorcycleId = s.MotorcycleTwo.MotorcycleId,
                    Brand = s.MotorcycleTwo.Brand.Name,
                    BrandImageUrl = s.MotorcycleTwo.Brand.ImageUrl.ToAbsoluteUrl(),
                    Model = s.MotorcycleTwo.BrandModel.Name,
                    BrandModelId = s.MotorcycleTwo.BrandModel.BrandModelId,
                    ImageUrl = s.MotorcycleTwo.BrandModel.ImageUrl.ToAbsoluteUrl(),
                    Rate = CalculateMotorcycleTwoRateCount(s),
                    VoteCount = s.MotorcycleTwoRateCount
                }
            }
        }).ToList();
        //var result = mapper.Map<List<GetAllMotorcycleComparisonsResponse>>(motorcycleComparisons);
        var response = new PagedResponse<GetAllMotorcycleComparisonsResponse>(result, count, request.PageIndex, request.PageSize);
        
        return Task.FromResult(response);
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