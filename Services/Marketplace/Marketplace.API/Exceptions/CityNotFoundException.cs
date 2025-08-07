using SadeceMotor.Shared.Exceptions;

namespace Marketplace.API.Exceptions;

public class CityNotFoundException(string message) : BaseException(StatusCodes.Status404NotFound, message);