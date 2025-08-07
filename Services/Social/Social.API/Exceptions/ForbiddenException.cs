using SadeceMotor.Shared.Exceptions;

namespace Social.API.Exceptions;

public class ForbiddenException(string message) : BaseException(StatusCodes.Status403Forbidden, message);