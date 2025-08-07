using SadeceMotor.Shared.Exceptions;

namespace ClassifiedAds.API.Exceptions;

public class CategoryRelatedToBrandException(string message) : BaseException(StatusCodes.Status423Locked, message)
{
}