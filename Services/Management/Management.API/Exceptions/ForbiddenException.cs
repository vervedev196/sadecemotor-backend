using SadeceMotor.Shared.Exceptions;

namespace Management.API.Exceptions;

public class ForbiddenException(string message) : BaseException(StatusCodes.Status403Forbidden, message);