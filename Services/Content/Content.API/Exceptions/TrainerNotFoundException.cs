using SadeceMotor.Shared.Exceptions;

namespace Content.API.Exceptions;

public class TrainerNotFoundException(string message) : BaseException(StatusCodes.Status404NotFound, message);