using SadeceMotor.Shared.Exceptions;

namespace ClassifiedAds.API.Exceptions;

public class ClassifiedAdMediaNotFoundException(string message) : BaseException(StatusCodes.Status404NotFound, message);