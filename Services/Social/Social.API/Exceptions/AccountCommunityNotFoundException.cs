using SadeceMotor.Shared.Exceptions;

namespace Social.API.Exceptions;

public class AccountCommunityNotFoundException(string message) : BaseException(StatusCodes.Status404NotFound, message);