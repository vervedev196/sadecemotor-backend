using SadeceMotor.Shared.Exceptions;

namespace Social.API.Exceptions;

public class EventCanNotBeClosedException(string message) : BaseException(StatusCodes.Status422UnprocessableEntity, message);