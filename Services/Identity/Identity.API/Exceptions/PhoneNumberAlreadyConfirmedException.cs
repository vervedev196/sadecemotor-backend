using SadeceMotor.Shared.Exceptions;

namespace Identity.API.Exceptions;

public class PhoneNumberAlreadyConfirmedException(string message) : BaseException(StatusCodes.Status409Conflict, message);