using SadeceMotor.Shared.Exceptions;

namespace ClassifiedAds.API.Exceptions;

public class CategoryRelatedToClassifiedAdException(string message) : BaseException(StatusCodes.Status423Locked, message)
{
    
}