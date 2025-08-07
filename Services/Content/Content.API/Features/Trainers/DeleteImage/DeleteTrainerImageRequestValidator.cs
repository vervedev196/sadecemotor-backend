using FluentValidation;

namespace Content.API.Features.Trainers.DeleteImage;

public class DeleteTrainerImageRequestValidator : AbstractValidator<DeleteTrainerImageRequest>
{
    public DeleteTrainerImageRequestValidator()
    {
        RuleFor(p => p.TrainerId).NotEqual(Guid.Empty);
    }
}