using SadeceMotor.Shared.Exceptions;

namespace Identity.API.Exceptions;

public class LocationNotFoundException(string message) : BaseException(StatusCodes.Status404NotFound, message);