using SadeceMotor.Shared.Exceptions;

namespace Social.API.Exceptions;

public class EventExpiredException(string message) : BaseException(StatusCodes.Status404NotFound, message);