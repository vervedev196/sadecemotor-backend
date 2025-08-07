using SadeceMotor.Shared.Exceptions;

namespace Content.API.Exceptions;

public class LessonNotFoundException(string message) : BaseException(StatusCodes.Status404NotFound, message);