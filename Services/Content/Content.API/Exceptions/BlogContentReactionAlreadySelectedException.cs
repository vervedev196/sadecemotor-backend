using SadeceMotor.Shared.Exceptions;

namespace Content.API.Exceptions;

public class BlogContentReactionAlreadySelectedException(string message) : BaseException(StatusCodes.Status409Conflict, message);