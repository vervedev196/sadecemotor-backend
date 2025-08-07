using SadeceMotor.Shared.Exceptions;

namespace Content.API.Exceptions;

public class ContentPageNotFoundException(string message) : BaseException(StatusCodes.Status404NotFound, message);