using SadeceMotor.Shared.Exceptions;

namespace Identity.API.Exceptions;

public class RoleNotCreatedException(string message) : BaseException(StatusCodes.Status400BadRequest, message);