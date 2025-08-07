using SadeceMotor.Shared.Exceptions;

namespace Social.API.Exceptions;

public class PendingFriendshipNotFoundException(string message) : BaseException(StatusCodes.Status404NotFound, message);