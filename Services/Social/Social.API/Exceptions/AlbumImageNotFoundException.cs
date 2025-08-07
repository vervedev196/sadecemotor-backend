using SadeceMotor.Shared.Exceptions;

namespace Social.API.Exceptions;

public class AlbumImageNotFoundException(string message) : BaseException(StatusCodes.Status404NotFound, message);