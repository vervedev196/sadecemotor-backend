using SadeceMotor.Shared.Exceptions;

namespace ClassifiedAds.API.Exceptions;

public class AcceleratePriceNotFoundException(string message) : BaseException(StatusCodes.Status404NotFound, message);