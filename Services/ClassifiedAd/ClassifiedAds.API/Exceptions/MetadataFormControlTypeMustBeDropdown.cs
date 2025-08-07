using SadeceMotor.Shared.Exceptions;

namespace ClassifiedAds.API.Exceptions;

public class MetadataFormControlTypeMustBeDropdownException(string message) : BaseException(StatusCodes.Status406NotAcceptable, message);