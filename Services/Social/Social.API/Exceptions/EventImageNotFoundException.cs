using SadeceMotor.Shared.Exceptions;

namespace Social.API.Exceptions;

public class EventImageNotFoundException(string message) : BaseException(StatusCodes.Status404NotFound, message);