using SadeceMotor.Shared.Exceptions;

namespace Social.API.Exceptions;

public class AccountClassifiedsNotFoundException(string message) : BaseException(StatusCodes.Status404NotFound, message);