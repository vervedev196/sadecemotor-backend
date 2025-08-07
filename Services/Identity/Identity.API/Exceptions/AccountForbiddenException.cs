using SadeceMotor.Shared.Exceptions;

namespace Identity.API.Exceptions;

public class AccountForbiddenException(string message) : BaseException(StatusCodes.Status403Forbidden, message);