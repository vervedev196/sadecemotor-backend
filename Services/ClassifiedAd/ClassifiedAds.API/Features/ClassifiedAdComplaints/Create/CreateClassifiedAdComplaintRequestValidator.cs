using FluentValidation;

namespace ClassifiedAds.API.Features.ClassifiedAdComplaints.Create;

public class CreateClassifiedAdComplaintRequestValidator : AbstractValidator<CreateClassifiedAdComplaintRequest>
{
    public CreateClassifiedAdComplaintRequestValidator()
    {
        RuleFor(request => request.Reason).NotEmpty().Length(0, 340);
        RuleFor(request => request.ClassifiedAdId).NotEmpty().NotEqual(Guid.Empty);
    }
}