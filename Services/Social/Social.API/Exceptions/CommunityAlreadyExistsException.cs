using SadeceMotor.Shared.Exceptions;

namespace Social.API.Exceptions;

public class CommunityAlreadyExistsException(string message) : BaseException(StatusCodes.Status409Conflict, message);