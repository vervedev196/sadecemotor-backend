using SadeceMotor.Shared.Exceptions;

namespace Marketplace.API.Exceptions;

public class CityOrTownNotFoundException(string message) : BaseException(StatusCodes.Status404NotFound, message);