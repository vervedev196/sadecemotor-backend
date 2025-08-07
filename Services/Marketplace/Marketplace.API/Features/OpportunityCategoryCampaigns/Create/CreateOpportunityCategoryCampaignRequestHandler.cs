using AutoMapper;
using MediatR;
using Marketplace.API.Constants;
using Marketplace.API.Exceptions;
using Marketplace.Data.Relational.Entities;
using Marketplace.Data.Relational.Interfaces;
using Marketplace.Data.Relational.Specifications.Companies;
using Marketplace.Data.Relational.Specifications.OpportunityCategories;
using Marketplace.Data.Relational.Specifications.OpportunityCategoryCampaigns;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Models;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Resolvers;

namespace Marketplace.API.Features.OpportunityCategoryCampaigns.Create
{
    public class CreateOpportunityCategoryCampaignRequestHandler(
        IOpportunityCategoryRepository opportunityCategoryRepository,
        IOpportunityCategoryCampaignRepository opportunityCategoryCampaignRepository,
        ICompanyRepository companyRepository,
        IMapper mapper, IStorage storage) : IRequestHandler<CreateOpportunityCategoryCampaignRequest, Response<CreateOpportunityCategoryCampaignResponse>>
    {
        public async Task<Response<CreateOpportunityCategoryCampaignResponse>> Handle(CreateOpportunityCategoryCampaignRequest request, CancellationToken cancellationToken)
        {
            if (!string.IsNullOrWhiteSpace(request.Slug))
            {
                request.Slug = request.Slug.Trim();
                var hasSlugSpecification = new GetCampaignBySlugSpecification(request.Slug);
                var hasSlug = opportunityCategoryCampaignRepository.Any(hasSlugSpecification);

                if (hasSlug)
                {
                    throw new OpportunityCategoryCampaignConflictException(ErrorMessages.OpportunityCategoryCampaignConflict);
                }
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

            string? imageUrl = null;
            if (request.Image != null)
            {
                string fileName = $"{Guid.NewGuid()}.webp";
                var bytes = await request.Image.FileGetByte();
                var image = SkiaSharpImageResizer.Resize(bytes);
                imageUrl = await storage.UploadFileAsync($"marketplace/categories/{request.CategoryId}", fileName, request.Image.ContentType, image.FileContents);
            }

            var opportunityCategoryCampaigns = new OpportunityCategoryCampaign(request.Title, imageUrl, request.Order, request.Slug, request.Url, request.StatusType,
                request.ShowOnHomepage, request.CategoryId, request.CompanyId, request.StartDate, request.EndDate, request.CreatedBy);

            opportunityCategoryCampaignRepository.Add(opportunityCategoryCampaigns);
            await opportunityCategoryCampaignRepository.SaveAsync(cancellationToken);

            var result = mapper.Map<CreateOpportunityCategoryCampaignResponse>(opportunityCategoryCampaigns);
            var response = new Response<CreateOpportunityCategoryCampaignResponse>(result);

            return response;
        }
    }
}
