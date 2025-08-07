using FluentValidation;

namespace Content.API.Features.Trainers.GetAll;

public class GetAllTrainersRequestValidator : AbstractValidator<GetAllTrainersRequest>
{
    public GetAllTrainersRequestValidator()
    {
        RuleFor(request => request.PageIndex).GreaterThanOrEqualTo(1);
        RuleFor(request => request.PageSize).GreaterThanOrEqualTo(1).LessThanOrEqualTo(100);
    }
}