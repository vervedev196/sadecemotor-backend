using SadeceMotor.Shared.Exceptions;

namespace Content.API.Exceptions;

public class LessonAlreadyExistsException(string message) : BaseException(StatusCodes.Status409Conflict, message);