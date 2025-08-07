using SadeceMotor.Shared.Exceptions;

namespace ClassifiedAds.API.Exceptions;

public class BrandAlreadyExistException(string message) : BaseException(StatusCodes.Status409Conflict, message);