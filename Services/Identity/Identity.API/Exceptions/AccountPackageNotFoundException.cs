using SadeceMotor.Shared.Exceptions;

namespace Identity.API.Exceptions;

public class AccountPackageNotFoundException(string message) : BaseException(StatusCodes.Status404NotFound, message);