using SadeceMotor.Shared.Exceptions;

namespace ClassifiedAds.API.Exceptions;

public class ClassifiedAdMediaVideoAlreadyExistsException(string message) : BaseException(StatusCodes.Status409Conflict, message);