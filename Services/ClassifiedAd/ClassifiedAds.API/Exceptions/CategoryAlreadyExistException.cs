using SadeceMotor.Shared.Exceptions;

namespace ClassifiedAds.API.Exceptions;

public class CategoryAlreadyExistException(string message) : BaseException(StatusCodes.Status409Conflict, message);