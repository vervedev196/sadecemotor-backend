using SadeceMotor.Shared.Exceptions;

namespace Social.API.Exceptions;

public class CannotAddYourselfAsFriendException(string message) : BaseException(StatusCodes.Status400BadRequest, message)
{
}