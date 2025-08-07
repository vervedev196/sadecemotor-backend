using SadeceMotor.Shared.Exceptions;

namespace ClassifiedAds.API.Exceptions;

public class VehicleTypeNotFoundException(string message):BaseException(StatusCodes.Status404NotFound, message);