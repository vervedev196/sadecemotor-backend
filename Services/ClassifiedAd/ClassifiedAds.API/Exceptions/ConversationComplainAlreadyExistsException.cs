using SadeceMotor.Shared.Exceptions;

namespace ClassifiedAds.API.Exceptions;

public class ConversationComplainAlreadyExistsException(string message) : BaseException(StatusCodes.Status409Conflict, message)
{
}