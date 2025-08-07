using SadeceMotor.Shared.Exceptions;

namespace Identity.API.Exceptions;

public class AytemizRegistrationAlreadyExistsException(string message) : BaseException(StatusCodes.Status400BadRequest, message);