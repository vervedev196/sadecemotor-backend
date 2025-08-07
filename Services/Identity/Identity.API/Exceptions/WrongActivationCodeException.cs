using SadeceMotor.Shared.Exceptions;

namespace Identity.API.Exceptions;

public class WrongActivationCodeException(string message) : BaseException(StatusCodes.Status400BadRequest, message);