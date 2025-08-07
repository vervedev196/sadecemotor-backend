using SadeceMotor.Shared.Exceptions;

namespace Identity.API.Exceptions;

public class PackagePeriodNotDefinedException(string message) : BaseException(StatusCodes.Status404NotFound, message);