using SadeceMotor.Shared.Exceptions;

namespace Social.API.Exceptions;

public class AlbumAlreadyExistsException(string message) : BaseException(StatusCodes.Status409Conflict, message);