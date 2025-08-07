using AutoMapper;
using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAds;
using ClassifiedAds.Data.Relational.Specifications.MetadataTypes;
using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.ClassifiedAds.GetAccountClassifiedAds;

public class GetAccountClassifiedAdsRequestHandler(
    IMetadataTypeConfigRepository metadataTypeConfigRepository,
    IFavoriteClassifiedAdRepository favoriteClassifiedAdRepository,
    IClassifiedAdRepository classifiedAdRepository,
    IMessageRepository messageRepository,
    IMapper mapper) : IRequestHandler<GetAccountClassifiedAdsRequest, PagedResponse<GetAccountClassifiedAdsResponse>>
{
    public async Task<PagedResponse<GetAccountClassifiedAdsResponse>> Handle(GetAccountClassifiedAdsRequest request,
        CancellationToken cancellationToken)
    {
        var metadataTypeConfigSpecification = new GetMetadataTypeConfigsByShowInListSpecification();
        var metadataTypeConfigs = metadataTypeConfigRepository.GetAll(metadataTypeConfigSpecification);
        var showInListMetadataTypeIds = metadataTypeConfigs.OrderBy(o => o.Order).Select(s => s.MetadataTypeId).ToList();

        var classifiedAdsSpecification = new GetClassifiedAdByCustomerIdSpecification(request.AccountId,
            showInListMetadataTypeIds, request.IsActive, request.OrderBy, request.CategoryType, request.PageIndex - 1, request.PageSize, "Metadata", "Media", "City", "Town",
            "Category", "Metadata.Value", "Metadata.Type", "ClassifiedAdEdit");
        var totalCount = classifiedAdRepository.Count(classifiedAdsSpecification);
        var classifiedAds = classifiedAdRepository.GetAll(classifiedAdsSpecification).ToList();
        var classifiedAdIds = classifiedAds.Select(s => s.ClassifiedAdId).ToList();

        var result = SetConversationAndFavoriteCountsAsync(classifiedAdIds, classifiedAds, showInListMetadataTypeIds);
        var response = new PagedResponse<GetAccountClassifiedAdsResponse>(result, totalCount,
            request.PageIndex,
            request.PageSize);

        return response;
    }

    private List<GetAccountClassifiedAdsResponse> SetConversationAndFavoriteCountsAsync(List<Guid> classifiedAdIds,
        IEnumerable<ClassifiedAd> classifiedAds, List<Guid> showInListMetadataTypeIds)
    {
        var favorites = favoriteClassifiedAdRepository.GetFavoriteClassifiedAdCounts(classifiedAdIds);

        var conversations = messageRepository.GetConversationCounts(classifiedAdIds);

        var result = mapper.Map<List<GetAccountClassifiedAdsResponse>>(classifiedAds);
        result.ForEach(f =>
        {
            if (f.HasEditReview)
            {
                f.Reason = "İlan düzenleme onay bekliyor";
            }

            f.ConversationCount = conversations.FirstOrDefault(d => d.Key == f.Id).Value;
            f.FavoriteCount = favorites.ContainsKey(f.Id) ? favorites.FirstOrDefault(d => d.Key == f.Id).Value : 0;
            var days = f.PublicationEndDate.HasValue ? (f.PublicationEndDate - DateTime.UtcNow).Value.Days : 0;
            f.PublicationEndDay = days > 0 ? days : 0;
            f.PublicationEndDate = f.UnPublishDate ?? f.PublicationEndDate;
            f.Metadata = showInListMetadataTypeIds.Join(f.Metadata, o => o, i => i.MetadataTypeId, (o, i) => i)
                .ToList();
        });
        return result;
    }
}