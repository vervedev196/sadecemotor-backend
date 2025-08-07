using SadeceMotor.Shared.Exceptions;

namespace ClassifiedAds.API.Exceptions;

public class ClassifiedAdNotFoundException(string message) : BaseException(StatusCodes.Status404NotFound, message);