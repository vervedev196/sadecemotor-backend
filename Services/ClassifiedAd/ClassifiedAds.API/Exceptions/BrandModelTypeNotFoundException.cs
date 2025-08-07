using SadeceMotor.Shared.Exceptions;

namespace ClassifiedAds.API.Exceptions;

public class BrandModelTypeNotFoundException(string message) : BaseException(StatusCodes.Status404NotFound, message);