using SadeceMotor.Shared.Exceptions;

namespace Social.API.Exceptions;

public class AccountNotFoundException(string message) : BaseException(StatusCodes.Status404NotFound, message);