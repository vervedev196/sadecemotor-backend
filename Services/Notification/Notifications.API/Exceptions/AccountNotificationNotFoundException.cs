using SadeceMotor.Shared.Exceptions;

namespace Notifications.API.Exceptions;

public class AccountNotificationNotFoundException(string message) : BaseException(StatusCodes.Status404NotFound, message);
public class ClassifiedAdNotFoundException(string message) : BaseException(StatusCodes.Status404NotFound, message);