using FluentValidation;

namespace ClassifiedAds.API.Features.ClassifiedAdEdits.Approve;

public class ApproveClassifiedAdEditByIdRequestValidator : AbstractValidator<ApproveClassifiedAdEditByIdRequest>
{
    public ApproveClassifiedAdEditByIdRequestValidator()
    {
        RuleFor(request => request.ClassifiedEditId).NotEmpty();
        RuleFor(request => request.AccountId).NotEmpty();
        RuleFor(request => request.RoleName).NotEmpty();
    }
}