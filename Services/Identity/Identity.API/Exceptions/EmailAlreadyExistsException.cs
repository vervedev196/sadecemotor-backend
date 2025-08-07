using SadeceMotor.Shared.Exceptions;

namespace Identity.API.Exceptions;

public class EmailAlreadyExistsException(string message) : BaseException(StatusCodes.Status409Conflict, message);