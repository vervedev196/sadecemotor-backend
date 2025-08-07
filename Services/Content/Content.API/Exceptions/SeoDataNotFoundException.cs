using SadeceMotor.Shared.Exceptions;

namespace Content.API.Exceptions;

public class SeoDataNotFoundException(string message) : BaseException(StatusCodes.Status409Conflict, message);