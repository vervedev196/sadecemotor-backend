using SadeceMotor.Shared.Exceptions;

namespace Identity.API.Exceptions;

public class PhoneNumberCannotBeEmptyException(string message) : BaseException(StatusCodes.Status400BadRequest, message);