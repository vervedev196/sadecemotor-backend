using SadeceMotor.Shared.Exceptions;

namespace ClassifiedAds.API.Exceptions;

public class MetadataValueNotFoundException(string message) : BaseException(StatusCodes.Status404NotFound, message);