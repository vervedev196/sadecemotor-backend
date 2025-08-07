using ClassifiedAds.Data.Relational.Enums;
using FluentValidation;

namespace ClassifiedAds.API.Features.External.CreateClassifiedAdMedias
{
    public class
        ExternalCreateClassifiedAdMediasRequestValidator : AbstractValidator<ExternalCreateClassifiedAdMediasRequest>
    {
        public ExternalCreateClassifiedAdMediasRequestValidator()
        {
            RuleFor(request => request.Order).GreaterThan(0);
            RuleFor(request => request.MediaType).IsInEnum();
            RuleFor(request => request.IsCover).Equal(false).When(
                w => w.MediaType is ClassifiedAdMediaType.EngineVideo or ClassifiedAdMediaType.Video,
                ApplyConditionTo.CurrentValidator);
            RuleFor(request => request.File).Must(file => file.Length < 524_288_000)
                .When(request => request.MediaType == ClassifiedAdMediaType.Video)
                .WithMessage("Dosya boyutu 500 MB'dan büyük olamaz.");

            RuleFor(request => request.File).Must(file => file.Length < 209_715_200)
                .When(request => request.MediaType == ClassifiedAdMediaType.EngineVideo)
                .WithMessage("Dosya boyutu 200 MB'dan büyük olamaz.");

            RuleFor(request => request.File).Must(file => file.Length < 15_728_640)
                .When(request => request.MediaType == ClassifiedAdMediaType.Image)
                .WithMessage("Dosya boyutu 15 MB'dan büyük olamaz.");
        }
    }
}