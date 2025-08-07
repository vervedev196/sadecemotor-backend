using SadeceMotor.Shared.Exceptions;

namespace ClassifiedAds.API.Exceptions;

public class ClassifiedAdCoverImageNotFoundException(string message) : BaseException(StatusCodes.Status406NotAcceptable, message);