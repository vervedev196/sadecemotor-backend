using SadeceMotor.Shared.Exceptions;

namespace Marketplace.API.Exceptions;

public class OpportunityCategoryNotFoundException(string message) : BaseException(StatusCodes.Status404NotFound, message);
