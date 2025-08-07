using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Enums;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAds;
using ClassifiedAds.Data.Relational.Specifications.Metadatas;
using ClassifiedAds.Data.Relational.Specifications.MetadataTypes;
using MediatR;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.ClassifiedAds.LatestDraft;

public class LatestDraftAdsRequestHandler(IClassifiedAdRepository classifiedAdRepository, IMetadataRepository metadataRepository,
    IMetadataTypeConfigRepository metadataTypeConfigRepository) : IRequestHandler<LatestDraftAdsRequest, Response<LatestDraftAdsResponse>>
{
    public Task<Response<LatestDraftAdsResponse>> Handle(LatestDraftAdsRequest request, CancellationToken cancellationToken)
    {
        var classifiedAdSpecification = new GetClassifiedAdByCustomerIdSpecification(request.AccountId, ClassifiedAdStatusType.Draft, "Media", "City");
        var classifiedAd = classifiedAdRepository.Get(classifiedAdSpecification);

        LatestDraftAdsResponse data = null;
        if (classifiedAd != null)
        {
            data = new LatestDraftAdsResponse
            {
                Id = classifiedAd.ClassifiedAdId,
                Title = classifiedAd.Title,
                Price = classifiedAd.Price,
                City = classifiedAd.City.Name
            };

            if (classifiedAd.Media != null)
            {
                var image = classifiedAd.Media?.FirstOrDefault(media => media.IsCover);
                data.ImageUrl = image != null ? image.Url : classifiedAd.Media?.FirstOrDefault(f => f.MediaType == ClassifiedAdMediaType.Image)?.Url;
                data.ImageUrl = data.ImageUrl.ToAbsoluteUrl();
            }

            var metadataTypeConfigsSpecification = new GetMetadataTypeConfigsByShowInListSpecification();
            var metadataTypeConfigs = metadataTypeConfigRepository.GetAll(metadataTypeConfigsSpecification);
            var types = metadataTypeConfigs.Select(s => s.MetadataTypeId).ToList();
            
            var metadataSpecification = new GetMetadataByClassifiedAdIdSpecification(classifiedAd.ClassifiedAdId, types, "Value");
            var metadata = metadataRepository.GetAll(metadataSpecification);

            data.Metadata = metadata.Select(s => s.MetadataValueId == null ? s.Text : s.Value.Value).ToList();
        }

        var response = new Response<LatestDraftAdsResponse>(data);
        return Task.FromResult(response);
    }
}