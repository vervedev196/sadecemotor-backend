using SadeceMotor.Shared.Exceptions;

namespace Social.API.Exceptions;

public class FriendshipAlreadyExistsException(string message) : BaseException(StatusCodes.Status409Conflict, message);