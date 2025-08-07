using SadeceMotor.Shared.Exceptions;

namespace Marketplace.API.Exceptions;

public class TownNotFoundException(string message) : BaseException(StatusCodes.Status404NotFound, message);