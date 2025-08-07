using SadeceMotor.Shared.Exceptions;

namespace Content.API.Exceptions;

public class AgreementStatusNotValidForUpdateException(string message) : BaseException(StatusCodes.Status403Forbidden, message);