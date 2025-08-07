using ClassifiedAds.API.Constants;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Enums;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAdEditMedias;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAdMedias;
using MediatR;

namespace ClassifiedAds.API.Features.ClassifiedAdMedias.Delete;

public class DeleteClassifiedAdMediaRequestHandler(
    IClassifiedAdMediaRepository classifiedAdMediaRepository,
    IClassifiedAdEditMediaRepository classifiedAdEditMediaRepository) : IRequestHandler<DeleteClassifiedAdMediaRequest>
{
    public async Task Handle(DeleteClassifiedAdMediaRequest request, CancellationToken cancellationToken)
    {
        var classifiedAdMediaSpecification = new GetClassifiedAdMediaByIdSpecification(request.Id, "ClassifiedAd", "ClassifiedAd.ClassifiedAdEdit");
        var classifiedAdMedia = classifiedAdMediaRepository.Get(classifiedAdMediaSpecification);

        if (classifiedAdMedia == null)
        {
            var classifiedAdEditMediaSpecification = new GetClassifiedAdEditMediaByClassifiedAdMediaIdSpecification(request.Id);
            var classifiedAdEditMedia = classifiedAdEditMediaRepository.Get(classifiedAdEditMediaSpecification);
            if (classifiedAdEditMedia == null)
            {
                throw new ClassifiedAdMediaNotFoundException(ErrorMessages.ClassifiedAdMediaNotFound);
            }
            classifiedAdEditMedia.DeleteFromMedia(request.DeletedBy);
            classifiedAdEditMediaRepository.Update(classifiedAdEditMedia);
            await classifiedAdEditMediaRepository.SaveAsync(cancellationToken);
            return;
        }
        if (classifiedAdMedia.ClassifiedAd.Status == ClassifiedAdStatusType.Draft)
        {
            classifiedAdMediaRepository.Remove(classifiedAdMedia);
            await classifiedAdMediaRepository.SaveAsync(cancellationToken);
        }
        else
        {
            var activeEdit = classifiedAdMedia.ClassifiedAd.ClassifiedAdEdit.FirstOrDefault(x => x.ChangeStatusType == ClassifiedAdChangeStatusType.Draft);
            if (activeEdit == null)
            {
                throw new ClassifiedAdMediaNotFoundException(ErrorMessages.ClassifiedAdMediaNotFound);
            }
            var classifiedAdEditMediaSpecification = new GetClassifiedAdEditMediaByIdSpecification(request.Id, activeEdit.ClassifiedAdEditId);
            var classifiedAdEditMedia = classifiedAdEditMediaRepository.Get(classifiedAdEditMediaSpecification);
        
            if (classifiedAdEditMedia == null)
            {
                var classifiedAdEditMediaModel = new ClassifiedAdEditMedia(classifiedAdMedia.ClassifiedAdMediaId, activeEdit.ClassifiedAdEditId, activeEdit.ClassifiedAdId, classifiedAdMedia.IsCover, classifiedAdMedia.Order, classifiedAdMedia.Url, classifiedAdMedia.MediaType, request.CreatedBy);
                classifiedAdEditMediaModel.Delete(request.DeletedBy);
                classifiedAdEditMediaRepository.Add(classifiedAdEditMediaModel);
                await classifiedAdEditMediaRepository.SaveAsync(cancellationToken);
            }
            else
            {
                classifiedAdEditMedia.Delete(request.DeletedBy);
                classifiedAdEditMediaRepository.Update(classifiedAdEditMedia);
                await classifiedAdEditMediaRepository.SaveAsync(cancellationToken);
            }
        }
        
    }
}