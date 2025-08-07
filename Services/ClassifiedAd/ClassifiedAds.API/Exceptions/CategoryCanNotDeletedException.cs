using SadeceMotor.Shared.Exceptions;

namespace ClassifiedAds.API.Exceptions;

public class CategoryCanNotDeletedException(string message) : BaseException(StatusCodes.Status406NotAcceptable, message)
{
}