using SadeceMotor.Shared.Exceptions;

namespace Marketplace.API.Exceptions;

public class CompanyNotFoundException(string message) : BaseException(StatusCodes.Status404NotFound, message);