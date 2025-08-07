using FluentValidation;
using SadeceMotor.Shared.Extensions;

namespace Marketplace.API.Features.OpportunityCategoryCampaigns.Update
{
    public class UpdateOpportunityCategoryCampaignRequestValidator : AbstractValidator<UpdateOpportunityCategoryCampaignRequest>
    {
        public UpdateOpportunityCategoryCampaignRequestValidator()
        {
            RuleFor(x => x.Id).NotEqual(Guid.Empty);
            RuleFor(x => x.CategoryId).NotEqual(Guid.Empty);
            RuleFor(x => x.CompanyId).NotEqual(Guid.Empty);
            RuleFor(x => x.Title).NotEmpty().MaximumLength(100);
            RuleFor(request => request.Image).Must(x => x.FileIsImage()).When(x => x.Image != null).WithMessage("Lütfen png, jpg, jpeg, veya webp formatında görsel yükleyiniz.");
        }
    }
}
