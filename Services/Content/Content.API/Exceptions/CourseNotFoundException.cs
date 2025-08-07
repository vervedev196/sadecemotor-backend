using SadeceMotor.Shared.Exceptions;

namespace Content.API.Exceptions;

public class CourseNotFoundException(string message) : BaseException(StatusCodes.Status404NotFound, message);