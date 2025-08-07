using SadeceMotor.Shared.Exceptions;

namespace ClassifiedAds.API.Exceptions;

public class ConversationNotFoundException(string message) : BaseException(StatusCodes.Status404NotFound, message)
{
}