using ClassifiedAds.API.Constants;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAdEditMedias;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAdMedias;
using MassTransit;
using MediatR;
using SadeceMotor.Shared.Contracts.ClassifiedAd.ClassifiedAds;

namespace ClassifiedAds.API.Features.ClassifiedAdMedias.CmsMediaDelete;

public class DeleteCmsClassifiedAdMediaRequestHandler(
    IClassifiedAdMediaRepository classifiedAdMediaRepository,
    IClassifiedAdEditMediaRepository classifiedAdEditMediaRepository,
    IBus bus) : IRequestHandler<DeleteCmsClassifiedAdMediaRequest>
{
    public async Task Handle(DeleteCmsClassifiedAdMediaRequest request, CancellationToken cancellationToken)
    {
        var classifiedAdMediaSpecification = new GetClassifiedAdMediaByIdSpecification(request.Id);
        var classifiedAdMedia = classifiedAdMediaRepository.Get(classifiedAdMediaSpecification);

        if (classifiedAdMedia == null)
        {
            var classifiedAdEditMediaSpecification = new GetClassifiedAdEditMediaByClassifiedAdMediaIdSpecification(request.Id);
            var classifiedAdEditMedia = classifiedAdEditMediaRepository.Get(classifiedAdEditMediaSpecification);
            if (classifiedAdEditMedia == null)
            {
                throw new ClassifiedAdMediaNotFoundException(ErrorMessages.ClassifiedAdMediaNotFound);
            }
        }

        classifiedAdMedia.Delete(request.DeletedBy);
        classifiedAdMediaRepository.Update(classifiedAdMedia);
        await classifiedAdMediaRepository.SaveAsync(cancellationToken);

        await bus.Publish(new ClassifiedAdEsSeedEvent(classifiedAdMedia.ClassifiedAdId), cancellationToken);
    }
}