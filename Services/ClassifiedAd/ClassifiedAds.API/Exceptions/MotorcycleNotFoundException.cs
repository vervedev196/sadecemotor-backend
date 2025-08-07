using SadeceMotor.Shared.Exceptions;

namespace ClassifiedAds.API.Exceptions;

public class MotorcycleNotFoundException(string message) : BaseException(StatusCodes.Status404NotFound, message);