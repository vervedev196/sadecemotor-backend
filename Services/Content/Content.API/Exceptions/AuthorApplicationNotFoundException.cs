using SadeceMotor.Shared.Exceptions;

namespace Content.API.Exceptions;

public class AuthorApplicationNotFoundException(string message) : BaseException(StatusCodes.Status404NotFound, message);