using SadeceMotor.Shared.Exceptions;

namespace Identity.API.Exceptions;

public class AppVersionNotFoundException(string message) : BaseException(StatusCodes.Status404NotFound, message);