using SadeceMotor.Shared.Exceptions;

namespace Identity.API.Exceptions;

public class ImageFormatException(string message) : BaseException(StatusCodes.Status403Forbidden, message);