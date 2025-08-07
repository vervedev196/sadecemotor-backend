using SadeceMotor.Shared.Exceptions;

namespace Content.API.Exceptions;

public class AgreementStatusNotValidForCreateException(string message) : BaseException(StatusCodes.Status403Forbidden, message);