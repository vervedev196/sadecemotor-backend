using AutoMapper;
using ClassifiedAds.API.Constants;
using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Enums;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAds;
using MassTransit;
using MediatR;
using SadeceMotor.Shared.Contracts.ClassifiedAd.ClassifiedAds;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Resolvers;

namespace ClassifiedAds.API.Features.ClassifiedAdMedias.CmsMediaAdded;

public class CreateCmsClassifiedAdMediaRequestHandler(
    IClassifiedAdRepository classifiedAdRepository,
    IClassifiedAdMediaRepository classifiedAdMediaRepository,
    IStorage storage,
    IBus bus,
    IMapper mapper)
    : IRequestHandler<CreateCmsClassifiedAdMediaRequest,
        SadeceMotor.Shared.Models.Response<CreateCmsClassifiedAdMediaResponse>>
{
    public async Task<SadeceMotor.Shared.Models.Response<CreateCmsClassifiedAdMediaResponse>> Handle(
        CreateCmsClassifiedAdMediaRequest request,
        CancellationToken cancellationToken)
    {
        var classifiedAdSpecification =
            new GetClassifiedAdByIdSpecification(request.ClassifiedAdId, "Media", "Category");
        var classifiedAd = classifiedAdRepository.Get(classifiedAdSpecification);

        if (classifiedAd == null)
        {
            throw new ClassifiedAdNotFoundException(ErrorMessages.ClassifiedAdNotFound);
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

        var classifiedAdMediaModel = new ClassifiedAdMedia(request.ClassifiedAdId, request.IsCover, request.Order,
            mediaUrl, mediaOriginalUrl, request.MediaType, request.CreatedBy);
        classifiedAdMediaRepository.Add(classifiedAdMediaModel);
        await classifiedAdMediaRepository.SaveAsync(cancellationToken);

        var result = mapper.Map<CreateCmsClassifiedAdMediaResponse>(classifiedAdMediaModel);
        var response = new SadeceMotor.Shared.Models.Response<CreateCmsClassifiedAdMediaResponse>(result);

        await bus.Publish(new ClassifiedAdEsSeedEvent(request.ClassifiedAdId), cancellationToken);
        return response;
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