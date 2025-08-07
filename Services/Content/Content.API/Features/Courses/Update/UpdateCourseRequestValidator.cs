using Content.API.Enums;
using FluentValidation;

namespace Content.API.Features.Courses.Update;

public class UpdateCourseRequestValidator : AbstractValidator<UpdateCourseRequest>
{
    public UpdateCourseRequestValidator()
    {
        RuleFor(p => p.CourseId).NotEqual(Guid.Empty);
        RuleFor(p => p.TrainerId).NotEqual(Guid.Empty);
        RuleFor(p => p.Title).NotEmpty().NotNull();
        RuleFor(p => p.Description).NotEmpty().NotNull();
        RuleFor(p => p.CourseType).IsInEnum();
        RuleFor(p => p.CourseStatus).IsInEnum();
        RuleFor(p => p.StartDate)
            .GreaterThanOrEqualTo(DateTime.UtcNow.Date)
            .When(p => p.CourseType != CourseType.Video)
            .WithMessage("Başlangıç tarihi bugünden önce olamaz!");
    }
}