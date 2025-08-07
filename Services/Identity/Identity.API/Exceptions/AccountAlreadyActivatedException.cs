using SadeceMotor.Shared.Exceptions;

namespace Identity.API.Exceptions;

public class AccountAlreadyActivatedException(string message) : BaseException(StatusCodes.Status409Conflict, message);