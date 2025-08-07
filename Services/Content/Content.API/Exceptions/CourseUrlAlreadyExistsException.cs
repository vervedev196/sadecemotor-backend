using SadeceMotor.Shared.Exceptions;

namespace Content.API.Exceptions;

public class CourseUrlAlreadyExistsException(string message) : BaseException(StatusCodes.Status409Conflict, message);