using FluentValidation;
using SadeceMotor.Shared.Extensions;

namespace Marketplace.API.Features.OpportunityCategoryCampaigns.Create
{
    public class CreateOpportunityCategoryCampaignRequestValidator : AbstractValidator<CreateOpportunityCategoryCampaignRequest>
    {
        public CreateOpportunityCategoryCampaignRequestValidator()
        {
            RuleFor(x => x.CategoryId).NotEqual(Guid.Empty).WithMessage("Kategori boş bırakılamaz");
            RuleFor(x => x.CompanyId).NotEqual(Guid.Empty).WithMessage("Şirket seçimi boş bırakılamaz");
            RuleFor(x => x.Title).NotEmpty().MaximumLength(100).WithMessage("Başlık 100 karakterden uzun olamaz.");
            RuleFor(request => request.Image).Must(x => x.FileIsImage()).When(x => x.Image != null).WithMessage("Lütfen png, jpg, jpeg, veya webp formatında görsel yükleyiniz.");
        }
    }
}
