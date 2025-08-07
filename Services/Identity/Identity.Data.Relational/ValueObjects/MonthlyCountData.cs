using Identity.Data.Relational.Enums;

namespace Identity.Data.Relational.ValueObjects;

public record MonthlyCountData(int Month, GenderType Gender, int Count);