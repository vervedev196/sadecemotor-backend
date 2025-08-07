using SadeceMotor.Shared.Exceptions;

namespace Content.API.Exceptions;

public class AccountNotFoundException(string message) : BaseException(StatusCodes.Status404NotFound, message)
{
}