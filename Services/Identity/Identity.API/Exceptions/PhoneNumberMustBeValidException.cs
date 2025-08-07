using SadeceMotor.Shared.Exceptions;

namespace Identity.API.Exceptions;

public class PhoneNumberMustBeValidException(string message) : BaseException(StatusCodes.Status400BadRequest, message);