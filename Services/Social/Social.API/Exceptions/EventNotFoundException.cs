using SadeceMotor.Shared.Exceptions;

namespace Social.API.Exceptions;

public class EventNotFoundException(string message) : BaseException(StatusCodes.Status404NotFound, message);