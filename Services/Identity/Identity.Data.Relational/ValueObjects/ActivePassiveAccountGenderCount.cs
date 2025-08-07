using Identity.Data.Relational.Enums;

namespace Identity.Data.Relational.ValueObjects;

public record ActivePassiveAccountGenderCount(GenderType Gender, bool IsActive, int Count);