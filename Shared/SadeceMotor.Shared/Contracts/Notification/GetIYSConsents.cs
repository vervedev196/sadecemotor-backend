using SadeceMotor.Shared.Enums;

namespace SadeceMotor.Shared.Contracts.Notification;

/// <summary>
/// Sends records waiting to be sent to IYS
/// </summary>
public record SendWaitingIysConsentsEvent;

/// <summary>
/// Checks IYS records for status
/// </summary>
public record CheckExistingIysConsentsEvent;
