using SadeceMotor.Shared.Exceptions;

namespace Identity.API.Exceptions;

public class AccountUsernameAlreadyExistException(string message)
    : BaseException(StatusCodes.Status409Conflict, message);