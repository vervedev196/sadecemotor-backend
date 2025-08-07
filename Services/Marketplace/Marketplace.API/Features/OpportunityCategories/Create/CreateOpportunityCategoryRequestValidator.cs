using FluentValidation;
using SadeceMotor.Shared.Extensions;

namespace Marketplace.API.Features.OpportunityCategories.Create
{
    public class CreateOpportunityCategoryRequestValidator : AbstractValidator<CreateOpportunityCategoryRequest>
    {
        public CreateOpportunityCategoryRequestValidator()
        {
            RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
            RuleFor(x => x.Slug).NotEmpty().MaximumLength(100);
            RuleFor(request => request.Image).Must(x => x.FileIsImage()).When(x => x.Image != null).WithMessage("Lütfen png, jpg, jpeg, veya webp formatında görsel yükleyiniz.");
        }
    }
}
