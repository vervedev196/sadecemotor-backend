using SadeceMotor.Shared.Exceptions;

namespace Content.API.Exceptions;

public class CourseAccountNotFoundException(string message) : BaseException(StatusCodes.Status404NotFound, message);