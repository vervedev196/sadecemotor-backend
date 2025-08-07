using Microsoft.AspNetCore.Http;
using SadeceMotor.Shared.Exceptions;

namespace Identity.Consumer.Exceptions;

public class DatabaseException(string message) : BaseException(StatusCodes.Status500InternalServerError, message)
{
}