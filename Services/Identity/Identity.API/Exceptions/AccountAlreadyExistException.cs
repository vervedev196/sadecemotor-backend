using SadeceMotor.Shared.Exceptions;

namespace Identity.API.Exceptions;

public class AccountAlreadyExistException(string message) : BaseException(StatusCodes.Status409Conflict, message);