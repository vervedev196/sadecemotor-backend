using SadeceMotor.Shared.Exceptions;

namespace Identity.API.Exceptions;

public class BusinessAccountNotActivatedException(string message) : BaseException(StatusCodes.Status403Forbidden, message);