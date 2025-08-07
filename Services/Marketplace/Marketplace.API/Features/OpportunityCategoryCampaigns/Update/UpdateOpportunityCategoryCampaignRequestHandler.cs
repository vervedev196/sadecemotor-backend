using MediatR;
using Marketplace.API.Constants;
using Marketplace.API.Exceptions;
using Marketplace.Data.Relational.Interfaces;
using Marketplace.Data.Relational.Specifications.Companies;
using Marketplace.Data.Relational.Specifications.OpportunityCategories;
using Marketplace.Data.Relational.Specifications.OpportunityCategoryCampaigns;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Resolvers;

namespace Marketplace.API.Features.OpportunityCategoryCampaigns.Update
{
    public class UpdateOpportunityCategoryCampaignRequestHandler(
                    IOpportunityCategoryRepository opportunityCategoryRepository,
                    IOpportunityCategoryCampaignRepository opportunityCategoryCampaignRepository,
                    ICompanyRepository companyRepository,
                    IStorage storage) : IRequestHandler<UpdateOpportunityCategoryCampaignRequest>
    {
        public async Task Handle(UpdateOpportunityCategoryCampaignRequest request, CancellationToken cancellationToken)
        {
            if (!string.IsNullOrWhiteSpace(request.Slug))
            {
                request.Slug = request.Slug.Trim();
                var hasSlugSpecification = new GetCampaignBySlugSpecification(request.Id, request.Slug);
                var hasSlug = opportunityCategoryCampaignRepository.Any(hasSlugSpecification);

                if (hasSlug)
                {
                    throw new OpportunityCategoryCampaignConflictException(ErrorMessages.OpportunityCategoryCampaignConflict);
                }
            }

            var opportunityCategoryCampaignSpecification = new GetCampaignByIdSpecification(request.Id);
            var opportunityCategoryCampaign = opportunityCategoryCampaignRepository.Get(opportunityCategoryCampaignSpecification);

            if (opportunityCategoryCampaign == null)
            {
                throw new OpportunityCategoryCampaignNotFoundException(ErrorMessages.OpportunityCategoryCampaignNotFound);
            }

            var opportunityCategorySpecification = new GetOpportunityCategoryByIdSpecification(request.CategoryId);
            var opportunityCategory = opportunityCategoryRepository.Any(opportunityCategorySpecification);

            if (!opportunityCategory)
            {
                throw new OpportunityCategoryNotFoundException(ErrorMessages.OpportunityCategoryNotFound);
            }

            var checkCompanyIdSpecification = new GetCompanyByIdSpecification(request.CompanyId);
            var checkCompany = companyRepository.Any(checkCompanyIdSpecification);
            if (!checkCompany)
            {
                throw new CompanyNotFoundException(ErrorMessages.CompanyNotFound);
            }

            var imageUrl = opportunityCategoryCampaign.ImageUrl;
            if (request.Image != null)
            {
                string fileName = $"{Guid.NewGuid()}.webp";
                var bytes = await request.Image.FileGetByte();
                var image = SkiaSharpImageResizer.Resize(bytes);
                imageUrl = await storage.UploadFileAsync($"marketplace/categories/{request.CategoryId}", fileName, request.Image.ContentType, image.FileContents);
            }

            opportunityCategoryCampaign.Update(request.Title, imageUrl, request.Order, request.Slug, request.Url, 
                request.StatusType.HasValue ? request.StatusType.Value : opportunityCategoryCampaign.StatusType, request.ShowOnHomepage, 
                request.CategoryId, request.CompanyId, request.StartDate, request.EndDate, request.ModifiedBy);

            opportunityCategoryCampaignRepository.Update(opportunityCategoryCampaign);
            await opportunityCategoryCampaignRepository.SaveAsync(cancellationToken);
        }
    }
}
