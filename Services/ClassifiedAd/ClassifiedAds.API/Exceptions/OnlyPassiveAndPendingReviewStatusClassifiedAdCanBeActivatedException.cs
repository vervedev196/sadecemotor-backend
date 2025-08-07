using SadeceMotor.Shared.Exceptions;

namespace ClassifiedAds.API.Exceptions;

public class OnlyPassiveAndPendingReviewStatusClassifiedAdCanBeActivatedException(string message) : BaseException(StatusCodes.Status409Conflict, message);