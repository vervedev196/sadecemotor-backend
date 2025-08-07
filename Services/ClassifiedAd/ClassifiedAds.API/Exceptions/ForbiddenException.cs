using SadeceMotor.Shared.Exceptions;

namespace ClassifiedAds.API.Exceptions;

public class ForbiddenException(string message) : BaseException(StatusCodes.Status403Forbidden, message);