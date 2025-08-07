using SadeceMotor.Shared.Exceptions;

namespace ClassifiedAds.API.Exceptions;

public class BrandModelAlreadyExistException(string message) : BaseException(StatusCodes.Status409Conflict, message);