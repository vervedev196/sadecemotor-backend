using FluentValidation;
using SadeceMotor.Shared.Extensions;

namespace Marketplace.API.Features.OpportunityCategories.Update
{
    public class UpdateOpportunityCategoryRequestValidator : AbstractValidator<UpdateOpportunityCategoryRequest>
    {
        public UpdateOpportunityCategoryRequestValidator()
        {
            RuleFor(x => x.OpportunityCategoryId).NotEqual(Guid.Empty);
            RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
            RuleFor(request => request.Image).Must(x => x.FileIsImage()).When(x => x.Image != null).WithMessage("Lütfen png, jpg, jpeg, veya webp formatında görsel yükleyiniz.");
        }
    }
}
