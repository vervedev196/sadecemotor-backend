using SadeceMotor.Shared.Exceptions;

namespace Social.API.Exceptions;

public class EventUnauthorizedException(string message) : BaseException(StatusCodes.Status401Unauthorized, message);