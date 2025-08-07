using SadeceMotor.Shared.Exceptions;

namespace Identity.API.Exceptions;

public class PackageNotFoundException(string message) : BaseException(StatusCodes.Status404NotFound, message);