using FluentValidation;

namespace Social.API.Features.Posts.Create;

public class CreatePostRequestValidator : AbstractValidator<CreatePostRequest>
{
    public CreatePostRequestValidator()
    {
        RuleFor(request => request.Content).NotEmpty().MaximumLength(340);
        RuleFor(request => request.Listing.Id).NotNull().When(request => request.Listing != null);
        RuleFor(request => request.Listing.Id).NotEqual(Guid.Empty).When(request => request.Listing != null);
        When(request => request.Medias != null, () =>
        {
            RuleFor(request => request.Medias).Must(medias => medias.Count <= 5);
            RuleForEach(request => request.Medias)
                .Must(media => IsAllowedMediaType(media))
                .WithMessage("Yüklenen medya türü geçerli değil. İzin verilen türler: .png, .jpg, .jpeg, .webp, .gif, .jfif, .mp4, .avi, .flv, .wmv, .mov, .3gp, .mkv");
        });

        When(request => request.Listing != null, () =>
        {
            RuleFor(request => request.Listing.Id).NotNull();
            RuleFor(request => request.Listing.Id).NotEqual(Guid.Empty);
        });
    }

    private bool IsAllowedMediaType(string mediaUrl)
    {
        var allowedExtensions = new[] { ".png", ".jpg", ".jpeg", ".webp", "gif", "jfif", ".mp4", ".avi", ".flv", ".wmv", ".mov", ".3gp", ".mkv" };

        try
        {
            var extension = Path.GetExtension(new Uri(mediaUrl).AbsolutePath).ToLower();
            return allowedExtensions.Contains(extension);
        }
        catch
        {
            return false;
        }
    }
}