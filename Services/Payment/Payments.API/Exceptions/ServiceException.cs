using SadeceMotor.Shared.Exceptions;

namespace Payments.API.Exceptions;

public class ServiceException(string message) : BaseException(StatusCodes.Status406NotAcceptable, message)
{
}