using SadeceMotor.Shared.Exceptions;

namespace Identity.API.Exceptions;

public class EidsValidationException(string message) : BaseException(StatusCodes.Status400BadRequest, message);

public class TaxNumberMustBeValidException(string message) : BaseException(StatusCodes.Status400BadRequest, message);

public class AccountAlreadyValidatedException(string message) : BaseException(StatusCodes.Status400BadRequest, message);