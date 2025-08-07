using SadeceMotor.Shared.Exceptions;

namespace Identity.API.Exceptions;

public class ClaimNotFoundException(string message) : BaseException(StatusCodes.Status404NotFound, message);