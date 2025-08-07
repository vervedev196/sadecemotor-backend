using SadeceMotor.Shared.Exceptions;

namespace Content.API.Exceptions;

public class CourseAccountAlreadyExistsException(string message) : BaseException(StatusCodes.Status409Conflict, message);