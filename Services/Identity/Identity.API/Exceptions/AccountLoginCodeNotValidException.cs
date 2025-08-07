using SadeceMotor.Shared.Exceptions;

namespace Identity.API.Exceptions;

public class AccountLoginCodeNotValidException(string message) : BaseException(StatusCodes.Status401Unauthorized, message);