using SadeceMotor.Shared.Exceptions;

namespace Identity.API.Exceptions;

public class NotAllowedUserNameException(string message) : BaseException(StatusCodes.Status418ImATeapot, message);