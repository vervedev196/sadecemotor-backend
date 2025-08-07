using SadeceMotor.Shared.Exceptions;

namespace Marketplace.API.Exceptions;

public class CompanyAlreadyExistException(string message) : BaseException(StatusCodes.Status409Conflict, message);