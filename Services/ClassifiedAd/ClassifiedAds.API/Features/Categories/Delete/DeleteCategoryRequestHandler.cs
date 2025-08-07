using ClassifiedAds.API.Constants;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.Relational.Specifications.Brands;
using ClassifiedAds.Data.Relational.Specifications.Categories;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAds.Models;
using ClassifiedAds.Data.Relational.Specifications.MetadataForms;
using ClassifiedAds.Data.Relational.Specifications.MetadataTypes;
using MediatR;

namespace ClassifiedAds.API.Features.Categories.Delete;

public class DeleteCategoryRequestHandler(
    ICategoryRepository categoryRepository,
    IBrandRepository brandRepository,
    IMetadataFormRepository metadataFormRepository,
    IClassifiedAdRepository classifiedAdRepository,
    IMetadataTypeRepository metadataTypeRepository) : IRequestHandler<DeleteCategoryRequest>
{
    public async Task Handle(DeleteCategoryRequest request, CancellationToken cancellationToken)
    {
        //throw new CategoryCanNotDeletedException(ErrorMessages.CategoryCanNotDeleted);

        var getCategoryByIdSpecification = new GetCategoryByIdSpecification(request.CategoryId);
        var category = categoryRepository.Get(getCategoryByIdSpecification);

        if (category == null)
        {
            throw new CategoryNotFoundException(ErrorMessages.CategoryNotFound);
        }

        var getBrandsByCategoryIdSpecification = new GetBrandsByCategoryIdSpecification(request.CategoryId);
        var anyBrand = brandRepository.Any(getBrandsByCategoryIdSpecification);
        if (anyBrand)
        {
            throw new CategoryRelatedToBrandException(ErrorMessages.CategoryRelatedToBrand);
        }

        var getMetadataFormsByCategoryIdSpecification =
            new GetMetadataFormsByCategoryIdSpecification(request.CategoryId);
        var anyMetadataForm = metadataFormRepository.Any(getMetadataFormsByCategoryIdSpecification);
        if (anyMetadataForm)
        {
            throw new CategoryRelatedToMetadataFormsException(ErrorMessages.CategoryRelatedToMetadataForm);
        }

        var getClassifiedAdByCategoryIdSpecification =
            new GetClassifiedAdByCategoryIdSpecification(request.CategoryId);
        var anyClassifiedAd = classifiedAdRepository.Any(getClassifiedAdByCategoryIdSpecification);
        if (anyClassifiedAd)
        {
            throw new CategoryRelatedToClassifiedAdException(ErrorMessages.CategoryRelatedToClassifiedAd);
        }

        var getMetadataTypeByCategoryIdSpecification = new GetMetadataTypeByCategoryIdSpecification(request.CategoryId);
        var anyMetadataType = metadataTypeRepository.Any(getMetadataTypeByCategoryIdSpecification);
        if (anyMetadataType)
        {
            throw new CategoryRelatedToMetadataTypeException(ErrorMessages.CategoryRelatedToMetadataType);
        }

        category.Delete(request.DeletedBy);
        categoryRepository.Update(category);
        await categoryRepository.SaveAsync(cancellationToken);
    }
}