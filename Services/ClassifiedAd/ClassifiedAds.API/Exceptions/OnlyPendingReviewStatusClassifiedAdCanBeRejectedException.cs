using SadeceMotor.Shared.Exceptions;

namespace ClassifiedAds.API.Exceptions;

public class OnlyPendingReviewStatusClassifiedAdCanBeRejectedException(string message) : BaseException(StatusCodes.Status409Conflict, message);