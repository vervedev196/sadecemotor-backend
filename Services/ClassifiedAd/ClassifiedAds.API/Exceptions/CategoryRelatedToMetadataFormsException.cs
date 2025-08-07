using SadeceMotor.Shared.Exceptions;

namespace ClassifiedAds.API.Exceptions;

public class CategoryRelatedToMetadataFormsException(string message) : BaseException(StatusCodes.Status423Locked, message)
{
    
}