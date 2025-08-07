using SadeceMotor.Shared.Enums;

namespace Identity.Data.Relational.ValueObjects;

public record ActivePassiveAccountCount(AccountType AccountType, bool IsActive, int Count);