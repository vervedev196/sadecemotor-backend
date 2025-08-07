using SadeceMotor.Shared.Exceptions;

namespace ClassifiedAds.API.Exceptions;

public class ClassifiedAdStatusCanBeActiveOrPassiveException(string message) : BaseException(StatusCodes.Status406NotAcceptable, message);
public class ClassifiedAdStatusNotAcceptableException(string message) : BaseException(StatusCodes.Status406NotAcceptable, message);