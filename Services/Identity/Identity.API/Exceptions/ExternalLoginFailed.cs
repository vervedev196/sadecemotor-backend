using SadeceMotor.Shared.Exceptions;

namespace Identity.API.Exceptions;

public class ExternalLoginFailed(string message) : BaseException(StatusCodes.Status400BadRequest, message);