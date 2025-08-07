using SadeceMotor.Shared.Exceptions;

namespace ClassifiedAds.API.Exceptions;

public class MetadataValueIsUsingException(string message) : BaseException(StatusCodes.Status406NotAcceptable, message);