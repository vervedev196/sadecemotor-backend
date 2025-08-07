using SadeceMotor.Shared.Exceptions;

namespace Social.API.Exceptions;

public class AlbumNotFoundException(string message) : BaseException(StatusCodes.Status404NotFound, message);