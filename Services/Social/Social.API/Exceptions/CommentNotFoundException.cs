using SadeceMotor.Shared.Exceptions;

namespace Social.API.Exceptions;

public class CommentNotFoundException(string message) : BaseException(StatusCodes.Status404NotFound, message);