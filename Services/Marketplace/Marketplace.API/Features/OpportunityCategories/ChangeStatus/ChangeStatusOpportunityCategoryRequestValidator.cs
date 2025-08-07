using FluentValidation;

namespace Marketplace.API.Features.OpportunityCategories.ChangeStatus
{
    public class ChangeStatusOpportunityCategoryRequestValidator : AbstractValidator<ChangeStatusOpportunityCategoryRequest>
    {
        public ChangeStatusOpportunityCategoryRequestValidator()
        {
            RuleFor(x => x.OpportunityCategoryId).NotEqual(Guid.Empty);
            RuleFor(x => x.StatusType).IsInEnum();
        }
    }
}
