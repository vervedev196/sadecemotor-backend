using SadeceMotor.Shared.Exceptions;

namespace Content.API.Exceptions;

public class AgreementNotFoundException(string message) : BaseException(StatusCodes.Status404NotFound, message);