using FluentValidation;

namespace Management.API.Features.Audits.Create;

public class CreateAuditLogRequestValidator : AbstractValidator<CreateAuditLogRequest>
{
    public CreateAuditLogRequestValidator()
    {
        RuleFor(request => request.Action).NotEmpty();
        RuleFor(request => request.Description).NotEmpty();
        RuleFor(request => request.AccountId).NotEqual(Guid.Empty);
    }
}