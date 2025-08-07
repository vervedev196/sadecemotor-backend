using SadeceMotor.Shared.Exceptions;

namespace Social.API.Exceptions;

public class EventStartDateNotValidException(string message) : BaseException(StatusCodes.Status400BadRequest, message);