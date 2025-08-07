using SadeceMotor.Shared.Exceptions;

namespace ClassifiedAds.API.Exceptions;

public class NoAllowedMediaTypeException(string message) : BaseException(StatusCodes.Status406NotAcceptable, message);