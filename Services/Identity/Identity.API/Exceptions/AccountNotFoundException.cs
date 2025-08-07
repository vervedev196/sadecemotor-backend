using SadeceMotor.Shared.Exceptions;

namespace Identity.API.Exceptions;

public class AccountNotFoundException(string message) : BaseException(StatusCodes.Status404NotFound, message);