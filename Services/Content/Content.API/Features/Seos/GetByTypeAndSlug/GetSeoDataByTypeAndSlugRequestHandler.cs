using AutoMapper;
using Content.API.Constants;
using Content.API.Data.Interfaces;
using Content.API.Enums;
using Content.API.Exceptions;
using Content.API.Specifications.Seos;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.Seos.GetByTypeAndSlug;

public class GetSeoDataByTypeAndSlugRequestHandler(ISeoDataRepository seoDataRepository, IMapper mapper) : IRequestHandler<GetSeoDataByTypeAndSlugRequest, Response<GetSeoDataByTypeAndSlugResponse>>
{
    public Task<Response<GetSeoDataByTypeAndSlugResponse>> Handle(GetSeoDataByTypeAndSlugRequest request, CancellationToken cancellationToken)
    {
        // TODO: should be removed
        var dataType = request.DataType == SeoDataType.MotoparkCategories ? SeoDataType.MarketplaceCategories :
            request.DataType == SeoDataType.MotoParkCategoryCampaigns ? SeoDataType.MarketplaceCategoryCampaigns : request.DataType;

        var getSeoDataByTypeAndSlugSpecification = new GetSeoDataByTypeAndSlugSpecification(dataType, request.Slug);
        var seoData = seoDataRepository.Get(getSeoDataByTypeAndSlugSpecification);

        if (seoData == null)
        {
            getSeoDataByTypeAndSlugSpecification = new GetSeoDataByTypeAndSlugSpecification(dataType, string.Empty);
            seoData = seoDataRepository.Get(getSeoDataByTypeAndSlugSpecification);
        }

        var result = mapper.Map<GetSeoDataByTypeAndSlugResponse>(seoData);
        var response = new Response<GetSeoDataByTypeAndSlugResponse>(result);

        return Task.FromResult(response);
    }
}