using SadeceMotor.Shared.Enums;

namespace SadeceMotor.Shared.Contracts.CommunicationPermission;

public record UnRegisterConsentEvent(
    CommunicationPermissionSourceType SourceType,
    Guid sourceId,
    string? email,
    bool? emailConsented,
    string? phoneNumber,
    bool? phoneNumberConsented);
    
    
    
public record DeleteConsentEvent(
    CommunicationPermissionSourceType SourceType,
    Guid sourceId);