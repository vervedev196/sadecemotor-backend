using AutoMapper;
using ClassifiedAds.API.Constants;
using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Enums;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAds;
using MediatR;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Models;
using SadeceMotor.Shared.Resolvers;

namespace ClassifiedAds.API.Features.ClassifiedAdMedias.Create;

public class CreateClassifiedAdMediaRequestHandler(
    IClassifiedAdRepository classifiedAdRepository,
    IClassifiedAdMediaRepository classifiedAdMediaRepository,
    IClassifiedAdEditMediaRepository classifiedAdEditMediaRepository,
    IStorage storage,
    IMapper mapper)
    : IRequestHandler<CreateClassifiedAdMediaRequest, Response<CreateClassifiedAdMediaResponse>>
{
    public async Task<Response<CreateClassifiedAdMediaResponse>> Handle(CreateClassifiedAdMediaRequest request,
        CancellationToken cancellationToken)
    {
        var classifiedAdSpecification =
            new GetClassifiedAdByIdSpecification(request.ClassifiedAdId, "Media", "Category", "ClassifiedAdEdit",
                "ClassifiedAdEdit.ClassifiedAdEditMedias");
        var classifiedAd = classifiedAdRepository.Get(classifiedAdSpecification);

        if (classifiedAd == null)
        {
            throw new ClassifiedAdNotFoundException(ErrorMessages.ClassifiedAdNotFound);
        }

        var activeEdit =
            classifiedAd.ClassifiedAdEdit.FirstOrDefault(w => w.ChangeStatusType == ClassifiedAdChangeStatusType.Draft);
        if (activeEdit == null)
        {
            CheckMedia(request, classifiedAd);
        }

        var fileDirectoryPath = $"classifiedAd/{request.ClassifiedAdId.ToString()}";
        var fileOriginalDirectoryPath = $"classifiedAd/{request.ClassifiedAdId.ToString()}/original";
        var fileName = GenerateMediaFileName(classifiedAd, fileDirectoryPath);

        var mediaUrl = string.Empty;
        var mediaOriginalUrl = string.Empty;
        if (request.MediaType == ClassifiedAdMediaType.Image)
        {
            fileName = $"{fileName}-{DateTime.UtcNow.Ticks}.webp";
            var originalImage = await SkiaSharpImageResizerV2.ImageData(request.File, request.RotateAngle);
            var watermarkedImage = await SkiaSharpImageResizerV2.DrawWatermark(originalImage, cancellationToken);
            mediaUrl = await storage.UploadFileAsync(fileDirectoryPath, fileName, "images/webp", watermarkedImage);
            mediaOriginalUrl =
                await storage.UploadFileAsync(fileOriginalDirectoryPath, fileName, "images/webp", originalImage);
        }
        else
        {
            mediaUrl = await storage.UploadFileAsync(fileDirectoryPath, fileName, request.File);
        }

        if (activeEdit?.ChangeStatusType == ClassifiedAdChangeStatusType.Draft &&
            classifiedAd.Status != ClassifiedAdStatusType.Draft)
        {
            if (request.IsCover)
            {
                var coverEditMedia = activeEdit.ClassifiedAdEditMedias?.FirstOrDefault(x => x.IsCover);
                if (coverEditMedia != null)
                {
                    coverEditMedia.SetIsCover(false);
                    classifiedAdEditMediaRepository.Update(coverEditMedia);
                }
                else
                {
                    var coverEditOldMedia = activeEdit.ClassifiedAd.Media?.FirstOrDefault(x => x.IsCover);
                    var newMediaEdit = new ClassifiedAdEditMedia(activeEdit.ClassifiedAdEditId, activeEdit.ClassifiedAdId, true, null, coverEditOldMedia.Url, coverEditOldMedia.OriginalUrl, coverEditOldMedia.MediaType, request.CreatedBy);
                    classifiedAdEditMediaRepository.Add(newMediaEdit);
                }
            }

            var classifiedAdEditMediaModel = new ClassifiedAdEditMedia(activeEdit.ClassifiedAdEditId,
                request.ClassifiedAdId, request.IsCover, request.Order, mediaUrl, mediaOriginalUrl, request.MediaType,
                request.CreatedBy);
            classifiedAdEditMediaRepository.Add(classifiedAdEditMediaModel);
            await classifiedAdEditMediaRepository.SaveAsync(cancellationToken);

            var result = mapper.Map<CreateClassifiedAdMediaResponse>(classifiedAdEditMediaModel);
            var response = new Response<CreateClassifiedAdMediaResponse>(result);

            return response;
        }
        else
        {
            var classifiedAdMediaModel = new ClassifiedAdMedia(request.ClassifiedAdId, request.IsCover, request.Order,
                mediaUrl, mediaOriginalUrl, request.MediaType, request.CreatedBy);
            classifiedAdMediaRepository.Add(classifiedAdMediaModel);
            await classifiedAdMediaRepository.SaveAsync(cancellationToken);

            var result = mapper.Map<CreateClassifiedAdMediaResponse>(classifiedAdMediaModel);
            var response = new Response<CreateClassifiedAdMediaResponse>(result);

            return response;
        }
    }

    private string GenerateMediaFileName(ClassifiedAd classifiedAd, string directoryPath)
    {
        var index = 1;
        var fileName = string.Empty;
        var path = $"{directoryPath}/{fileName}";

        do
        {
            fileName = $"{classifiedAd.Title.GenerateSlug()}-{classifiedAd.Media.Count + index++}";
            path = $"{directoryPath}/{fileName}";
        } while (classifiedAd.Media.Any(x => x.Url == path));

        return fileName;
    }

    private void CheckMedia(CreateClassifiedAdMediaRequest request, ClassifiedAd classifiedAd)
    {
        if (classifiedAd.Media.Count == 0) return;

        if (classifiedAd.Category.CategoryType != CategoryType.Motorcycle &&
            (request.MediaType is ClassifiedAdMediaType.EngineVideo or ClassifiedAdMediaType.Video))
        {
            throw new NoAllowedMediaTypeException(ErrorMessages.NotAllowedMediaType);
        }

        if (request.IsCover)
        {
            var classifiedAdMedia = classifiedAd.Media.FirstOrDefault(x => x.IsCover);
            if (classifiedAdMedia != null)
            {
                classifiedAdMedia.SetIsCover(false);
                classifiedAdMediaRepository.Update(classifiedAdMedia);
            }
        }

        switch (request.MediaType)
        {
            //toplam media sayısı 2 olabilir 
            case ClassifiedAdMediaType.EngineVideo:
            {
                var classifiedAdMedia = classifiedAd.Media.Any(x => x.MediaType == ClassifiedAdMediaType.EngineVideo);
                if (classifiedAdMedia)
                {
                    throw new ClassifiedAdMediaEngineVideoAlreadyExistsException(ErrorMessages
                        .ClassifiedAdMediaEngineVideoAlreadyExists);
                }

                break;
            }
            case ClassifiedAdMediaType.Video:
            {
                var classifiedAdMedia = classifiedAd.Media.Count(x => x.MediaType == ClassifiedAdMediaType.EngineVideo);
                if (classifiedAdMedia >= 2)
                {
                    throw new ClassifiedAdMediaVideoAlreadyExistsException(ErrorMessages
                        .ClassifiedAdMediaVideoAlreadyExists);
                }

                break;
            }
        }
    }
}