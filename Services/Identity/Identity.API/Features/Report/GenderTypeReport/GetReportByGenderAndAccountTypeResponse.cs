using Identity.Data.Relational.Enums;
using SadeceMotor.Shared.Enums;

namespace Identity.API.Features.Report.GenderTypeReport;

public class GetReportByGenderAndAccountTypeResponse
{
    public AccountType AccountType { get; set; }
    public GenderType Gender { get; set; }
    public int Count { get; set; }
}