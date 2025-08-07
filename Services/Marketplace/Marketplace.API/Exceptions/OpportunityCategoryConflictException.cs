using SadeceMotor.Shared.Exceptions;

namespace Marketplace.API.Exceptions;

public class OpportunityCategoryConflictException(string message) : BaseException(StatusCodes.Status409Conflict, message);
