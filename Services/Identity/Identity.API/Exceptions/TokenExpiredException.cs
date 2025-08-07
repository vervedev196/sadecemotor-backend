using SadeceMotor.Shared.Exceptions;

namespace Identity.API.Exceptions;

public class TokenExpiredException(string message) : BaseException(StatusCodes.Status419AuthenticationTimeout, message);