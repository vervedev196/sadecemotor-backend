using SadeceMotor.Shared.Exceptions;

namespace Social.API.Exceptions;

public class PostCannotBeSharedException(string message) : BaseException(StatusCodes.Status422UnprocessableEntity, message);