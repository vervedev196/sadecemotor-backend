using SadeceMotor.Shared.Exceptions;

namespace Payments.API.Exceptions;

public class AccountNotFoundException(string message) : BaseException(StatusCodes.Status400BadRequest, message);

public class AytemizAccountNotFoundException(string message) : BaseException(StatusCodes.Status400BadRequest, message);