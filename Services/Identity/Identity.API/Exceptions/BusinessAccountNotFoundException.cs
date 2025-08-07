using SadeceMotor.Shared.Exceptions;

namespace Identity.API.Exceptions;

public class BusinessAccountNotFoundException(string message) : BaseException(StatusCodes.Status404NotFound, message);
public class BusinessAccountAlreadyExistException(string message) : BaseException(StatusCodes.Status404NotFound, message);