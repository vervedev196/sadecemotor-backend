using SadeceMotor.Shared.Exceptions;

namespace Social.API.Exceptions;

public class PostNotFoundException(string message) : BaseException(StatusCodes.Status404NotFound, message);