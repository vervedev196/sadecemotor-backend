using SadeceMotor.Shared.Exceptions;

namespace ClassifiedAds.API.Exceptions;

public class BrandModelNotFoundException(string message) : BaseException(StatusCodes.Status404NotFound, message);