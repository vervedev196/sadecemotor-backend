using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAdMedias;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAds;
using FFMpegCore;
using FFMpegCore.Enums;
using MassTransit;
using SadeceMotor.Shared.Contracts.ClassifiedAd.ClassifiedAds;
using SadeceMotor.Shared.Interfaces;

namespace Media.Consumer.Consumers;

public class VideoConverterConsumer(IClassifiedAdRepository classifiedAdRepository, IClassifiedAdMediaRepository classifiedAdMediaRepository, IStorage storage)
    : IConsumer<ClassifiedAdApprovedEvent>, IConsumer<ClassifiedAdUpdatedEvent>
{
    public async Task Consume(ConsumeContext<ClassifiedAdApprovedEvent> context)
    {
        await Process(context.Message.ClassifiedAdId);
    }

    public async Task Consume(ConsumeContext<ClassifiedAdUpdatedEvent> context)
    {
        await Process(context.Message.ClassifiedAdId);
    }

    private async Task Process(Guid classifiedAdId)
    {
        var classifiedSpecification = new GetClassifiedAdByIdSpecification(classifiedAdId, "Media");
        var classifiedAd = classifiedAdRepository.Get(classifiedSpecification);

        if (classifiedAd == null)
        {
            return;
        }

        var medias = classifiedAd.Media.Where(media => Path.GetExtension(media.Url) == ".mov").ToList();
        if (medias.Count == 0)
        {
            return;
        }

        foreach (var media in medias)
        {
            var input = media.Url.StartsWith("/") ? media.Url[1..] : media.Url;

            var inputStream = await storage.DownloadFileAsync(input);
            if (inputStream == null)
            {
                continue;
            }

            var inputFileName = Path.GetFileName(input);

            await using (var fileStream = File.Create(inputFileName))
            {
                await inputStream.CopyToAsync(fileStream);
            }

            var output = inputFileName.Replace(".mov", ".mp4");
            var processor = FFMpegArguments.FromFileInput(inputFileName)
                .OutputToFile(output, true, options =>
                {
                    options.WithVideoCodec(VideoCodec.LibX264);
                    options.WithAudioCodec(AudioCodec.Aac);
                    options.WithVariableBitrate(2);
                    options.WithFastStart();
                });
            var result = processor.ProcessSynchronously();
            if (result)
            {
                const string mimeType = "video/mp4";
                var directoryName = Path.GetDirectoryName(media.Url);
                directoryName = directoryName.StartsWith("/") ? directoryName[1..] : directoryName;
                var fileName = Path.GetFileName(output);
                var bytes = await File.ReadAllBytesAsync(output);
                var uploadedUrl = await storage.UploadConvertedVideoAsync(directoryName, fileName, mimeType, bytes);
                
                var currentClassifiedAdMediaSpecification = new GetClassifiedAdMediaByIdSpecification(media.ClassifiedAdMediaId);
                var currentClassifiedAdMedia = classifiedAdMediaRepository.Get(currentClassifiedAdMediaSpecification);

                if (currentClassifiedAdMedia == null)
                {
                    continue;
                }
                
                classifiedAdMediaRepository.Remove(currentClassifiedAdMedia);
                
                var classifiedAdMedia = new ClassifiedAdMedia(media.ClassifiedAdId, media.IsCover, media.Order, $"/{uploadedUrl}", media.MediaType, media.CreatedBy);
                classifiedAdMediaRepository.Add(classifiedAdMedia);
                
                await classifiedAdRepository.SaveAsync();
            }
        }
    }
}

public class VideoConverterConsumerDefinition : ConsumerDefinition<VideoConverterConsumer>
{
    public VideoConverterConsumerDefinition()
    {
        EndpointName = "video_converter";
        ConcurrentMessageLimit = 1;
    }

    protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator, IConsumerConfigurator<VideoConverterConsumer> consumerConfigurator, IRegistrationContext context)
    {
        endpointConfigurator.UseMessageRetry(retry => retry.Interval(3, TimeSpan.FromSeconds(2)));
    }
}