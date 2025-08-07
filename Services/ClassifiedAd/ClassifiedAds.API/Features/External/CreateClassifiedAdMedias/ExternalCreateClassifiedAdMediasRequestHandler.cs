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

namespace ClassifiedAds.API.Features.External.CreateClassifiedAdMedias
{
    public class ExternalCreateClassifiedAdMediasRequestHandler(
        IClassifiedAdRepository classifiedAdRepository,
        IClassifiedAdMediaRepository classifiedAdMediaRepository,
        IStorage storage,
        IMapper mapper,
        IBus bus)
        : IRequestHandler<ExternalCreateClassifiedAdMediasRequest,
            SadeceMotor.Shared.Models.Response<ExternalCreateClassifiedAdMediasResponse>>
    {
        public async Task<SadeceMotor.Shared.Models.Response<ExternalCreateClassifiedAdMediasResponse>> Handle(
            ExternalCreateClassifiedAdMediasRequest request,
            CancellationToken cancellationToken)
        {
            var classifiedAdSpecification =
                new GetClassifiedAdByIdSpecification(request.ClassifiedAdId, "Media", "Category");
            var classifiedAd = classifiedAdRepository.Get(classifiedAdSpecification);

            if (classifiedAd == null)
            {
                throw new ClassifiedAdNotFoundException(ErrorMessages.ClassifiedAdNotFound);
            }

            CheckMedia(request, classifiedAd);
            var fileDirectoryPath = $"classifiedAd/{request.ClassifiedAdId.ToString()}-{DateTime.UtcNow.Ticks}";
            var fileName = GenerateMediaFileName(classifiedAd, fileDirectoryPath);

            var mediaUrl = string.Empty;
            bool watermarkApplied = false;

            if (request.MediaType == ClassifiedAdMediaType.Image)
            {
                fileName = $"{fileName}.webp";
                var bytes = await GetBytes(request.File);
                var image = SkiaSharpImageResizer.ResizeWithRotate(bytes, 0);
                var fileContents = image.FileContents;

                if (request.ApplyWatermark)
                {
                    var watermarkImage =
                        await File.ReadAllBytesAsync("Assets/sadecemotor-logo-grey.png", cancellationToken);
                    fileContents = SkiaSharpImageResizer.DrawWatermark(image.FileContents, watermarkImage);
                    watermarkApplied = true;
                }

                mediaUrl = await storage.UploadFileAsync(fileDirectoryPath, fileName, "images/webp", fileContents);
            }
            else
            {
                mediaUrl = await storage.UploadFileAsync(fileDirectoryPath, fileName, request.File);
            }

            var classifiedAdMediaModel = new ClassifiedAdMedia(request.ClassifiedAdId, request.IsCover, request.Order,
                mediaUrl, request.MediaType, request.CreatedBy);
            classifiedAdMediaRepository.Add(classifiedAdMediaModel);
            await classifiedAdMediaRepository.SaveAsync(cancellationToken);

            var result = mapper.Map<ExternalCreateClassifiedAdMediasResponse>(classifiedAdMediaModel);
            result.WatermarkApplied = watermarkApplied;
            var response = new SadeceMotor.Shared.Models.Response<ExternalCreateClassifiedAdMediasResponse>(result);
            await bus.Publish(new ClassifiedAdEsSeedEvent(request.ClassifiedAdId), cancellationToken);
            return response;
        }

        private async Task<byte[]> GetBytes(IFormFile file)
        {
            using var stream = new MemoryStream();
            await file.CopyToAsync(stream);
            var result = stream.ToArray();
            return result;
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

        private void CheckMedia(ExternalCreateClassifiedAdMediasRequest request, ClassifiedAd classifiedAd)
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
                    var classifiedAdMedia =
                        classifiedAd.Media.Any(x => x.MediaType == ClassifiedAdMediaType.EngineVideo);
                    if (classifiedAdMedia)
                    {
                        throw new ClassifiedAdMediaEngineVideoAlreadyExistsException(ErrorMessages
                            .ClassifiedAdMediaEngineVideoAlreadyExists);
                    }

                    break;
                }
                case ClassifiedAdMediaType.Video:
                {
                    var classifiedAdMedia =
                        classifiedAd.Media.Count(x => x.MediaType == ClassifiedAdMediaType.EngineVideo);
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
}