using SadeceMotor.Shared.Exceptions;

namespace ClassifiedAds.API.Exceptions;

public class MotorcycleComparisonRatingAlreadyExistsException(string message) : BaseException(StatusCodes.Status409Conflict, message);