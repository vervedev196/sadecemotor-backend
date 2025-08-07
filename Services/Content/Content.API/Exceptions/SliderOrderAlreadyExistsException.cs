using SadeceMotor.Shared.Exceptions;

namespace Content.API.Exceptions;

public class SliderOrderAlreadyExistsException(string message) : BaseException(StatusCodes.Status409Conflict, message);