using SadeceMotor.Shared.Exceptions;

namespace ClassifiedAds.API.Exceptions;

public class MotorcyclesAlreadyExistException(string message) : BaseException(StatusCodes.Status409Conflict, message)
{
}