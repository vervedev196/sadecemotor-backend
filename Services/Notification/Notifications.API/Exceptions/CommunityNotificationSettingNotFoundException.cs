using SadeceMotor.Shared.Exceptions;

namespace Notifications.API.Exceptions;

public class CommunityNotificationSettingNotFoundException(string message) : BaseException(StatusCodes.Status404NotFound, message);