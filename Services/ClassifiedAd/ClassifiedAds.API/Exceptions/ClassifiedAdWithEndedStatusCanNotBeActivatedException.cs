using SadeceMotor.Shared.Exceptions;

namespace ClassifiedAds.API.Exceptions;

public class ClassifiedAdWithEndedStatusCanNotBeActivatedException(string message) : BaseException(StatusCodes.Status409Conflict, message);