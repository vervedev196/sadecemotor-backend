using FluentValidation;

namespace Content.API.Features.Trainers.GetById;

public class GetTrainerByIdRequestValidator : AbstractValidator<GetTrainerByIdRequest>
{
    public GetTrainerByIdRequestValidator()
    {
        RuleFor(p => p.TrainerId).NotEqual(Guid.Empty);
    }
}