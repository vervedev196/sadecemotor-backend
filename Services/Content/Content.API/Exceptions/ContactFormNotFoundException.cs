using SadeceMotor.Shared.Exceptions;

namespace Content.API.Exceptions;

public class ContactFormNotFoundException(string message) : BaseException(StatusCodes.Status404NotFound, message);