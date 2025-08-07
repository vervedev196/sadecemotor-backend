using SadeceMotor.Shared.Exceptions;

namespace Identity.API.Exceptions
{
    public class ClaimAlreadyExistException(string message) : BaseException(StatusCodes.Status409Conflict, message);
}
