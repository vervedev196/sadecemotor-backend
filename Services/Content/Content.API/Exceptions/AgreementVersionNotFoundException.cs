using SadeceMotor.Shared.Exceptions;

namespace Content.API.Exceptions;

public class AgreementVersionNotFoundException(string message) : BaseException(StatusCodes.Status404NotFound, message);