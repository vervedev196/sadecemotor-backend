using SadeceMotor.Shared.Exceptions;

namespace Content.API.Exceptions;

public class ImageFormatException(string message) : BaseException(StatusCodes.Status403Forbidden, message);