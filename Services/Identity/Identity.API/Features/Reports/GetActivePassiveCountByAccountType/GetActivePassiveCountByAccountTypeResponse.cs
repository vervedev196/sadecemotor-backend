using SadeceMotor.Shared.Enums;

namespace Identity.API.Features.Reports.GetActivePassiveCountByAccountType;

public class GetActivePassiveCountByAccountTypeResponse
{
    public AccountType AccountType { get; set; }
    public bool IsActive { get; set; }
    public int Count { get; set; }
}