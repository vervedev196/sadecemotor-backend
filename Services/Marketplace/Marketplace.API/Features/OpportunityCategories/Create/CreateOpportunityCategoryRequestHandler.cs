using AutoMapper;
using MediatR;
using Marketplace.API.Constants;
using Marketplace.API.Exceptions;
using Marketplace.Data.Relational.Entities;
using Marketplace.Data.Relational.Interfaces;
using Marketplace.Data.Relational.Specifications.OpportunityCategories;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Models;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Resolvers;

namespace Marketplace.API.Features.OpportunityCategories.Create
{
    public class CreateOpportunityCategoryRequestHandler(
        IOpportunityCategoryRepository opportunityCategoryRepository, 
        IMapper mapper, 
        IStorage storage) : IRequestHandler<CreateOpportunityCategoryRequest, Response<CreateOpportunityCategoryResponse>>
    {
        public async Task<Response<CreateOpportunityCategoryResponse>> Handle(CreateOpportunityCategoryRequest request, CancellationToken cancellationToken)
        {
            request.Slug = request.Slug.Trim();
            var hasOpportunityCategorySlugSpecification = new GetOpportunityCategoryBySlugSpecification(request.Slug);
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

            string? imageUrl = null;
            if (request.Image != null)
            {
                string fileName = $"{Guid.NewGuid()}.webp";
                var bytes = await request.Image.FileGetByte();
                var image = SkiaSharpImageResizer.Resize(bytes);
                imageUrl = await storage.UploadFileAsync("marketplace/categories", fileName, request.Image.ContentType, image.FileContents);
            }

            string? mobileImageUrl = null;
            if (request.MobileImage != null)
            {
                string fileName = $"{Guid.NewGuid()}.webp";
                var bytes = await request.MobileImage.FileGetByte();
                var image = SkiaSharpImageResizer.Resize(bytes);
                imageUrl = await storage.UploadFileAsync("marketplace/categories", fileName, request.MobileImage.ContentType, image.FileContents);
            }

            string? iconUrl = null;
            if (request.Icon != null)
            {
                string fileName = $"{Guid.NewGuid()}.webp";
                var bytes = await request.Icon.FileGetByte();
                var image = SkiaSharpImageResizer.Resize(bytes);
                imageUrl = await storage.UploadFileAsync("marketplace/categories", fileName, request.Icon.ContentType, image.FileContents);
            }

            var opportunityCategory = new OpportunityCategory(request.Name, request.IsComingSoon, request.Order, request.ShowOnHomepage,
                                                              request.StatusType, imageUrl, mobileImageUrl, iconUrl, request.CategoryType, request.ParentId, request.CreatedBy);

            opportunityCategoryRepository.Add(opportunityCategory);
            await opportunityCategoryRepository.SaveAsync(cancellationToken);

            var result = mapper.Map<CreateOpportunityCategoryResponse>(opportunityCategory);
            var response = new Response<CreateOpportunityCategoryResponse>(result);

            return response;
        }
    }
}
