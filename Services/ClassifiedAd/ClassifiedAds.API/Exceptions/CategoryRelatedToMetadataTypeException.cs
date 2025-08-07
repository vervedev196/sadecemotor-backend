using SadeceMotor.Shared.Exceptions;

namespace ClassifiedAds.API.Exceptions;

public class CategoryRelatedToMetadataTypeException(string message) : BaseException(StatusCodes.Status423Locked, message)
{
    
}