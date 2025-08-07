using SadeceMotor.Shared.Exceptions;

namespace Content.API.Exceptions;

public class SliderPositionNotFoundException(string message) : BaseException(StatusCodes.Status404NotFound, message);