using SadeceMotor.Shared.Exceptions;

namespace Identity.API.Exceptions;

public class ActivatedAccountPackageCanNotDeleteException(string message) : BaseException(StatusCodes.Status403Forbidden, message);