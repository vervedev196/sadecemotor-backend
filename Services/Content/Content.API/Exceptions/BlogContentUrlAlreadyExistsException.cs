using SadeceMotor.Shared.Exceptions;

namespace Content.API.Exceptions;

public class BlogContentUrlAlreadyExistsException(string message) : BaseException(StatusCodes.Status409Conflict, message);