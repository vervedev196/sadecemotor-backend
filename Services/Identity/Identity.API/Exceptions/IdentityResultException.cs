using SadeceMotor.Shared.Exceptions;

namespace Identity.API.Exceptions;

public class IdentityResultException(IEnumerable<string> messages) : BaseException(StatusCodes.Status400BadRequest, string.Join(",", messages));