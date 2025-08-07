using SadeceMotor.Shared.Exceptions;

namespace ClassifiedAds.API.Exceptions;

public class VehicleTypeAlreadyExistException(string message):BaseException(StatusCodes.Status409Conflict, message);