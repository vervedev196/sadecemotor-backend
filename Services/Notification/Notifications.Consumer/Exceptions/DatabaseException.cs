using Microsoft.AspNetCore.Http;
using SadeceMotor.Shared.Exceptions;

namespace Notifications.Consumer.Exceptions;

public class DatabaseException(string message) : BaseException(StatusCodes.Status500InternalServerError, message)
{
}

public class GrpcDataException(string message) : BaseException(StatusCodes.Status500InternalServerError, message)
{
}