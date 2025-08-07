using SadeceMotor.Shared.Exceptions;

namespace ClassifiedAds.API.Exceptions;

public class FavoriteClassifiedAdAlreadyExistException(string message) : BaseException(StatusCodes.Status409Conflict, message)
{
}