using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Enums;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAds;
using ClassifiedAds.Data.Relational.Specifications.Metadatas;
using ClassifiedAds.Data.Relational.Specifications.MetadataTypes;
using MediatR;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.ClassifiedAds.DeleteLatestDrafts;

public class DeleteLatestDraftAdsRequestHandler(IClassifiedAdRepository classifiedAdRepository, IMetadataRepository metadataRepository,
    IMetadataTypeConfigRepository metadataTypeConfigRepository) : IRequestHandler<DeleteLatestDraftAdsRequest>
{
    public async Task Handle(DeleteLatestDraftAdsRequest request, CancellationToken cancellationToken)
    {
        var classifiedAdSpecification = new GetClassifiedAdByCustomerIdSpecification(request.AccountId, ClassifiedAdStatusType.Draft);
        var classifiedAds = classifiedAdRepository.GetAll(classifiedAdSpecification).ToList();

        classifiedAds.ForEach(classifiedAd =>
        {
            classifiedAd.ChangeStatus(ClassifiedAdStatusType.DeletedDraft, "Clean Draft History", request.ModifiedBy);
            classifiedAdRepository.Update(classifiedAd);
        });
        
        await classifiedAdRepository.SaveAsync(cancellationToken);
    }
}