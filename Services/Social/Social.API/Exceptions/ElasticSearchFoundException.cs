using SadeceMotor.Shared.Exceptions;

namespace Social.API.Exceptions;

public class ElasticSearchFoundException(string message) : BaseException(StatusCodes.Status500InternalServerError, message)
{
}