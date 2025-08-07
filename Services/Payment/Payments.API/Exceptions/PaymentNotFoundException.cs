using SadeceMotor.Shared.Exceptions;

namespace Payments.API.Exceptions;

public class PaymentNotFoundException(string message) : BaseException(StatusCodes.Status406NotAcceptable, message)
{
}

public class PaymentFailedException(string message) : BaseException(StatusCodes.Status400BadRequest, message)
{
}

public class PaymentAmountCanNotBeZeroException(string message) : BaseException(StatusCodes.Status406NotAcceptable, message)
{
}