using AutoMapper;
using MediatR;
using Marketplace.API.Constants;
using Marketplace.API.Exceptions;
using Marketplace.Data.Relational.Interfaces;
using Marketplace.Data.Relational.Specifications.OpportunityCategories;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Resolvers;

namespace Marketplace.API.Features.OpportunityCategories.Update
{
    public class UpdateOpportunityCategoryRequestHandler(
        IOpportunityCategoryRepository opportunityCategoryRepository, 
        IMapper mapper, IStorage storage) : IRequestHandler<UpdateOpportunityCategoryRequest>
    {
        public async Task Handle(UpdateOpportunityCategoryRequest request, CancellationToken cancellationToken)
        {
            request.Slug = request.Slug.Trim();
            var opportunityCategorySpecification = new GetOpportunityCategoryByIdSpecification(request.OpportunityCategoryId);
            var opportunityCategory = opportunityCategoryRepository.Get(opportunityCategorySpecification);

            if(opportunityCategory == null)
            {
                throw new OpportunityCategoryNotFoundException(ErrorMessages.OpportunityCategoryNotFound);
            }

            var hasOpportunityCategorySlugSpecification = new GetOpportunityCategoryBySlugSpecification(opportunityCategory.OpportunityCategoryId, request.Slug);
            var hasOpportunityCategorySlug = opportunityCategoryRepository.Any(hasOpportunityCategorySlugSpecification);

            if (hasOpportunityCategorySlug)
            {
                throw new OpportunityCategoryConflictException(ErrorMessages.OpportunityCategoryConflict);
            }
            
            if (request.ParentId.HasValue)
            {
                var parentExistsSpecification = new GetOpportunityCategoryByIdSpecification(request.ParentId.Value);
                var parentExists = opportunityCategoryRepository.Any(parentExistsSpecification);

                if (!parentExists)
                {
                    throw new OpportunityCategoryNotFoundException(ErrorMessages.OpportunityParentCategoryNotFound);
                }
            }

            opportunityCategory.Update(request.Name, request.IsComingSoon, request.Order, request.ShowOnHomepage, request.ParentId, request.ModifiedBy);

            var imageUrl = opportunityCategory.ImageUrl;
            if (request.Image != null)
            {
                string fileName = $"{Guid.NewGuid()}.webp";
                var bytes = await request.Image.FileGetByte();
                var image = SkiaSharpImageResizer.Resize(bytes);
                imageUrl = await storage.UploadFileAsync("marketplace/categories", fileName, request.Image.ContentType, image.FileContents);
            }

            var mobileImageUrl = opportunityCategory.MobileImageUrl;
            if (request.MobileImage != null)
            {
                string fileName = $"{Guid.NewGuid()}.webp";
                var bytes = await request.MobileImage.FileGetByte();
                var image = SkiaSharpImageResizer.Resize(bytes);
                imageUrl = await storage.UploadFileAsync("marketplace/categories", fileName, request.MobileImage.ContentType, image.FileContents);
            }

            var iconUrl = opportunityCategory.IconUrl;
            if (request.Icon != null)
            {
                string fileName = $"{Guid.NewGuid()}.webp";
                var bytes = await request.Icon.FileGetByte();
                var image = SkiaSharpImageResizer.Resize(bytes);
                imageUrl = await storage.UploadFileAsync("marketplace/categories", fileName, request.Icon.ContentType, image.FileContents);
            }

            opportunityCategory.ChangeImageUrl(imageUrl, request.ModifiedBy);
            opportunityCategory.ChangeMobileImageUrl(mobileImageUrl, request.ModifiedBy);
            opportunityCategory.ChangeIconUrl(iconUrl, request.ModifiedBy);

            if (request.StatusType.HasValue)
            {
                opportunityCategory.ChangeStatusType(request.StatusType.Value, request.ModifiedBy);
            }
            if (request.CategoryType.HasValue)
            {
                opportunityCategory.ChangeCategoryType(request.CategoryType.Value, request.ModifiedBy);
            }

            opportunityCategoryRepository.Update(opportunityCategory);
            await opportunityCategoryRepository.SaveAsync(cancellationToken);
        }
    }
}
