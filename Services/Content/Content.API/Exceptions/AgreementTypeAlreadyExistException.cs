using SadeceMotor.Shared.Exceptions;

namespace Content.API.Exceptions;

public class AgreementTypeAlreadyExistException(string message) : BaseException(StatusCodes.Status409Conflict, message);