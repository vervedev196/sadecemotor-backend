using SadeceMotor.Shared.Exceptions;

namespace Content.API.Exceptions;

public class SliderNotFoundException(string message) : BaseException(StatusCodes.Status404NotFound, message);