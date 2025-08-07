using SadeceMotor.Shared.Exceptions;

namespace ClassifiedAds.API.Exceptions;

public class TownNotFoundException(string message) : BaseException(StatusCodes.Status404NotFound, message);