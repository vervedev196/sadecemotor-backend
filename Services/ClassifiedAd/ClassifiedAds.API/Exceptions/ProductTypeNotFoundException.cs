using SadeceMotor.Shared.Exceptions;

namespace ClassifiedAds.API.Exceptions;

public class ProductTypeNotFoundException(string message) : BaseException(StatusCodes.Status404NotFound, message);