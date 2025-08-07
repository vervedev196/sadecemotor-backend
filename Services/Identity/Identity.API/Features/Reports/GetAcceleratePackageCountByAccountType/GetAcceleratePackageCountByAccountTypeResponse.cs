using SadeceMotor.Shared.Enums;

namespace Identity.API.Features.Reports.GetAcceleratePackageCountByAccountType;

public class GetAcceleratePackageCountByAccountTypeResponse
{
    public AccountType AccountType { get; set; }
    public int Count { get; set; }
}