using ClassifiedAds.API.Constants;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Enums;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAdEditMedias;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAdMedias;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAds;
using MediatR;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Resolvers;

namespace ClassifiedAds.API.Features.ClassifiedAdMedias.Update;

public class UpdateClassifiedAdMediaRequestHandler(
    IClassifiedAdMediaRepository classifiedAdMediaRepository,
    IClassifiedAdRepository classifiedAdRepository,
    IStorage storage,
    ILogger<UpdateClassifiedAdMediaRequestHandler> logger,
    IClassifiedAdEditMediaRepository classifiedAdEditMediaRepository) : IRequestHandler<UpdateClassifiedAdMediaRequest>
{
    public async Task Handle(UpdateClassifiedAdMediaRequest request, CancellationToken cancellationToken)
    {
        var classifiedAdSpecification = new GetClassifiedAdByIdSpecification(request.ClassifiedAdId, "Media", "ClassifiedAdEdit");
        var classifiedAd = classifiedAdRepository.Get(classifiedAdSpecification);

        if (classifiedAd == null)
        {
            throw new ClassifiedAdNotFoundException(ErrorMessages.ClassifiedAdNotFound);
        }

//"Media", "Category",
// "ClassifiedAdEdit",
// "ClassifiedAdEdit.ClassifiedAdEditMedias"
        if (classifiedAd.Status == ClassifiedAdStatusType.Draft)
        {
            var classifiedAdMediaSpecification = new GetClassifiedAdMediaByIdSpecification(request.ClassifiedAdMediaId);
            var classifiedAdMedia = classifiedAdMediaRepository.Get(classifiedAdMediaSpecification);

            if (request.RotateAngle.HasValue && request.MediaType == ClassifiedAdMediaType.Image && !string.IsNullOrEmpty(classifiedAdMedia.OriginalUrl))
            {
                var fileDirectoryPath = $"classifiedAd/{request.ClassifiedAdId.ToString()}";
                var fileOriginalDirectoryPath = $"classifiedAd/{request.ClassifiedAdId.ToString()}/original";
                var fileName = GenerateMediaFileName(classifiedAd, fileDirectoryPath);

                fileName = $"{fileName}-{DateTime.UtcNow.Ticks}.webp";
                var imageUrl = classifiedAdMedia.OriginalUrl;

                using var httpClient = new HttpClient();
                try
                {
                    var originalImage = await SkiaSharpImageResizerV2.FetchImage(imageUrl.ToAbsoluteUrl(),
                        request.RotateAngle.Value);
                    var watermarkedImage =
                        await SkiaSharpImageResizerV2.DrawWatermark(originalImage, cancellationToken);
                    var originalMediaUrl = await storage.UploadFileAsync(fileOriginalDirectoryPath, fileName,
                        "images/webp", originalImage);
                    var mediaUrl = await storage.UploadFileAsync(fileDirectoryPath, fileName, "images/webp",
                        watermarkedImage);
                    classifiedAdMedia.UpdateMediaUrl(mediaUrl, originalMediaUrl);
                }
                catch (Exception ex)
                {
                    logger.LogError($"Resim indirilirken hata oluştu: {ex.Message}");
                }
            }

            classifiedAdMedia.Update(request.IsCover, request.Order, request.MediaType, request.ModifiedBy);
            classifiedAdMediaRepository.Update(classifiedAdMedia);
            await classifiedAdMediaRepository.SaveAsync(cancellationToken);
        }
        else
        {
            var activeEdit = classifiedAd.ClassifiedAdEdit.FirstOrDefault(x => x.ChangeStatusType == ClassifiedAdChangeStatusType.Draft);
            if (activeEdit == null)
            {
                throw new ClassifiedAdMediaNotFoundException(ErrorMessages.ClassifiedAdMediaNotFound);
            }

            var classifiedAdEditMediaSpecification =
                new GetClassifiedAdEditMediaByIdSpecification(request.ClassifiedAdMediaId,
                    activeEdit.ClassifiedAdEditId);
            var classifiedAdEditMedia = classifiedAdEditMediaRepository.Get(classifiedAdEditMediaSpecification);

            if (classifiedAdEditMedia == null)
            {
                var classifiedAdMedia = classifiedAd.Media.FirstOrDefault(f => f.ClassifiedAdMediaId == request.ClassifiedAdMediaId);

                if (classifiedAdMedia == null)
                {
                    throw new ClassifiedAdMediaNotFoundException(ErrorMessages.ClassifiedAdMediaNotFound);
                }

                if (request.RotateAngle.HasValue && request.MediaType == ClassifiedAdMediaType.Image && !string.IsNullOrEmpty(classifiedAdMedia.OriginalUrl))
                {
                    var fileDirectoryPath = $"classifiedAd/{request.ClassifiedAdId.ToString()}";
                    var fileOriginalDirectoryPath = $"classifiedAd/{request.ClassifiedAdId.ToString()}/original";
                    var fileName = GenerateMediaFileName(classifiedAd, fileDirectoryPath);

                    fileName = $"{fileName}-{DateTime.UtcNow.Ticks}.webp";
                    var imageUrl = classifiedAdMedia.OriginalUrl;
                    using var httpClient = new HttpClient();
                    try
                    {
                        var originalImage = await SkiaSharpImageResizerV2.FetchImage(imageUrl.ToAbsoluteUrl(),
                            request.RotateAngle.Value);
                        var watermarkedImage =
                            await SkiaSharpImageResizerV2.DrawWatermark(originalImage, cancellationToken);
                        var originalMediaUrl = await storage.UploadFileAsync(fileOriginalDirectoryPath, fileName,
                            "images/webp", originalImage);
                        var mediaUrl = await storage.UploadFileAsync(fileDirectoryPath, fileName, "images/webp",
                            watermarkedImage);
                        var classifiedAdEditMediaModel = new ClassifiedAdEditMedia(
                            classifiedAdMedia.ClassifiedAdMediaId,
                            activeEdit.ClassifiedAdEditId, activeEdit.ClassifiedAdId, request.IsCover,
                            request.Order,
                            mediaUrl, originalMediaUrl, request.MediaType, classifiedAdMedia.CreatedBy);
                        classifiedAdEditMediaRepository.Add(classifiedAdEditMediaModel);
                        await classifiedAdEditMediaRepository.SaveAsync(cancellationToken);
                    }
                    catch (Exception ex)
                    {
                        logger.LogError($"Resim indirilirken hata oluştu: {ex.Message}");
                    }
                }
                else
                {
                    var classifiedAdEditMediaModel = new ClassifiedAdEditMedia(classifiedAdMedia.ClassifiedAdMediaId,
                        activeEdit.ClassifiedAdEditId, activeEdit.ClassifiedAdId, request.IsCover, request.Order,
                        classifiedAdMedia.Url, classifiedAdMedia.OriginalUrl, request.MediaType,
                        classifiedAdMedia.CreatedBy);
                    classifiedAdEditMediaRepository.Add(classifiedAdEditMediaModel);
                    await classifiedAdEditMediaRepository.SaveAsync(cancellationToken);
                }
            }
            else
            {
                if (request.RotateAngle.HasValue && request.MediaType == ClassifiedAdMediaType.Image)
                {
                    var fileDirectoryPath = $"classifiedAd/{request.ClassifiedAdId.ToString()}";
                    var fileOriginalDirectoryPath = $"classifiedAd/{request.ClassifiedAdId.ToString()}/original";
                    var fileName = GenerateMediaFileName(classifiedAd, fileDirectoryPath);

                    fileName = $"{fileName}-{DateTime.UtcNow.Ticks}.webp";
                    var imageUrl = classifiedAdEditMedia.OriginalUrl;
                    if (!string.IsNullOrEmpty(imageUrl))
                    {
                        try
                        {
                            var originalImage = await SkiaSharpImageResizerV2.FetchImage(imageUrl.ToAbsoluteUrl(),
                                request.RotateAngle.Value);
                            var watermarkedImage =
                                await SkiaSharpImageResizerV2.DrawWatermark(originalImage, cancellationToken);
                            var originalMediaUrl = await storage.UploadFileAsync(fileOriginalDirectoryPath, fileName,
                                "images/webp", originalImage);
                            var mediaUrl = await storage.UploadFileAsync(fileDirectoryPath, fileName, "images/webp",
                                watermarkedImage);
                            classifiedAdEditMedia.UpdateImageUrl(mediaUrl, originalMediaUrl, request.ModifiedBy);
                        }
                        catch (Exception ex)
                        {
                            logger.LogError($"Resim indirilirken hata oluştu: {ex.Message}");
                        }
                    }
                }

                classifiedAdEditMedia.Update(request.IsCover, request.Order, request.MediaType, request.ModifiedBy);
                classifiedAdEditMediaRepository.Update(classifiedAdEditMedia);
                await classifiedAdEditMediaRepository.SaveAsync(cancellationToken);
            }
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
}