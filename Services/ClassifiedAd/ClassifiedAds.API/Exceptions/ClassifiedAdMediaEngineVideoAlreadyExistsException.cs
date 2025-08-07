using SadeceMotor.Shared.Exceptions;

namespace ClassifiedAds.API.Exceptions;

public class ClassifiedAdMediaEngineVideoAlreadyExistsException(string message) : BaseException(StatusCodes.Status409Conflict, message);