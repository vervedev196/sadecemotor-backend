using SadeceMotor.Shared.Exceptions;

namespace Identity.API.Exceptions;

public class RoleAlreadyExistException(string message) : BaseException(StatusCodes.Status409Conflict, message);