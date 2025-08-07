using SadeceMotor.Shared.Enums;

namespace SadeceMotor.Shared.Contracts.CommunicationPermission;

public record RegisterConsentEvent(
    CommunicationPermissionSourceType SourceType,
    Guid sourceId,
    AccountType accountType,
    string? email,
    bool? emailConsented,
    string? phoneNumber,
    bool? phoneNumberConsented);