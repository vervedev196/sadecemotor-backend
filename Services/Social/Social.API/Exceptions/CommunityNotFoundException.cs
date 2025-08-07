using SadeceMotor.Shared.Exceptions;

namespace Social.API.Exceptions;

public class CommunityNotFoundException(string message) : BaseException(StatusCodes.Status404NotFound, message);
public class CommunityUnauthorizedException(string message) : BaseException(StatusCodes.Status401Unauthorized, message);