using SadeceMotor.Shared.Exceptions;

namespace ClassifiedAds.API.Exceptions;

public class BrandModelRelatedToClassifiedAdException(string message):BaseException(StatusCodes.Status409Conflict, message)
{
    
}