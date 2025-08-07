using SadeceMotor.Shared.Exceptions;

namespace Social.API.Exceptions;

public class DefaultAlbumCannotBeDeletedException(string message) : BaseException(StatusCodes.Status400BadRequest, message);