using Identity.Data.Relational.Enums;

namespace Identity.API.Features.Reports.GetActivePassiveCountByGender;

public class GetActivePassiveCountByGenderResponse
{
    public bool IsActive { get; set; }
    public GenderType Gender { get; set; }
    public int Count { get; set; }
}