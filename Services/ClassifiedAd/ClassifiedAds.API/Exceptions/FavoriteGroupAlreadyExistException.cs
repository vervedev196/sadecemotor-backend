using SadeceMotor.Shared.Exceptions;

namespace ClassifiedAds.API.Exceptions;

public class FavoriteGroupAlreadyExistException(string message) : BaseException(StatusCodes.Status409Conflict, message)
{
}