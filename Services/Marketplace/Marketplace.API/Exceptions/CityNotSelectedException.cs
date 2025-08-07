using SadeceMotor.Shared.Exceptions;

namespace Marketplace.API.Exceptions;

public class CityNotSelectedException(string message) : BaseException(StatusCodes.Status400BadRequest, message);