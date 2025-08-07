using SadeceMotor.Shared.Exceptions;

namespace Notifications.API.Exceptions;

public class AccountPermissionNotFoundException(string message) : BaseException(StatusCodes.Status404NotFound, message);