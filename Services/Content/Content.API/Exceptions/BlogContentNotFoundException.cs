using SadeceMotor.Shared.Exceptions;

namespace Content.API.Exceptions;

public class BlogContentNotFoundException(string message) : BaseException(StatusCodes.Status404NotFound, message);