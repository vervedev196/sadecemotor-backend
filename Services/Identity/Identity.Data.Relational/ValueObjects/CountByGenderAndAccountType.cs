using Identity.Data.Relational.Enums;
using SadeceMotor.Shared.Enums;

namespace Identity.Data.Relational.ValueObjects;

public record CountByGenderAndAccountType(GenderType Gender, AccountType AccountType, int Count);