using SadeceMotor.Shared.Exceptions;

namespace ClassifiedAds.API.Exceptions;

public class DynamicFormValueMissingException(string message) : BaseException(StatusCodes.Status406NotAcceptable, message);
public class DynamicFormValueNotFoundException(string message) : BaseException(StatusCodes.Status406NotAcceptable, message);
public class UsedSparePartsConditionNotAllowedException(string message) : BaseException(StatusCodes.Status406NotAcceptable, message);