using AutoMapper;
using ClassifiedAds.API.Constants;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.Relational.Specifications.Categories;
using ClassifiedAds.Data.Relational.Specifications.MetadataForms;
using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.ClassifiedAds.GetFilters;

public class GetFiltersRequestHandler(ICategoryRepository categoryRepository, IMetadataFormRepository metadataFormRepository, IMapper mapper) 
    : IRequestHandler<GetFiltersRequest, Response<List<GetFiltersResponse>>>
{
    public Task<Response<List<GetFiltersResponse>>> Handle(GetFiltersRequest request, CancellationToken cancellationToken)
    {
        var categorySpecification = new GetCategoryByIdSpecification(request.CategoryId);
        var category = categoryRepository.Get(categorySpecification);

        if (category == null)
        {
            throw new CategoryNotFoundException(ErrorMessages.CategoryNotFound);
        }

        var metadataTypesSpecification = new GetMetadataFormsByCategoryIdSpecification(request.CategoryId, true, "MetadataType.MetadataValues");
        var metadataTypes = metadataFormRepository.GetAll(metadataTypesSpecification);

        var result = mapper.Map<List<GetFiltersResponse>>(metadataTypes);
        var response = new Response<List<GetFiltersResponse>>(result);

        return Task.FromResult(response);
    }
}