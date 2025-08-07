using SadeceMotor.Shared.Exceptions;

namespace ClassifiedAds.API.Exceptions;

public class ClassifiedAdEditNotFoundException(string message) : BaseException(StatusCodes.Status404NotFound, message);