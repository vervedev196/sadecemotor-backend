using SadeceMotor.Shared.Exceptions;

namespace Content.API.Exceptions;

public class BlogCategoryNotFoundException(string message) : BaseException(StatusCodes.Status404NotFound, message);