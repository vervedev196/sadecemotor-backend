using SadeceMotor.Shared.Exceptions;

namespace ClassifiedAds.API.Exceptions;

public class BrandPoolNotFoundException(string message) : BaseException(StatusCodes.Status404NotFound, message);