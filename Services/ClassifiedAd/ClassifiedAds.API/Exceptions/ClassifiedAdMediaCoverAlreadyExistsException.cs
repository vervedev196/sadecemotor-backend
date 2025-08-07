using SadeceMotor.Shared.Exceptions;

namespace ClassifiedAds.API.Exceptions;

public class ClassifiedAdMediaCoverAlreadyExistsException(string message) : BaseException(StatusCodes.Status409Conflict, message);