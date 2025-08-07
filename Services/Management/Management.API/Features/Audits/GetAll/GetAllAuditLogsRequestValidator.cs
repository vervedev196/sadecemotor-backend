using FluentValidation;

namespace Management.API.Features.Audits.GetAll;

public class GetAllAuditLogsRequestValidator : AbstractValidator<GetAllAuditLogsRequest>
{
    public GetAllAuditLogsRequestValidator()
    {
        RuleFor(request => request.PageIndex).GreaterThanOrEqualTo(1);
        RuleFor(request => request.PageSize).GreaterThanOrEqualTo(1).LessThanOrEqualTo(100);
    }
}