using SadeceMotor.Shared.Exceptions;

namespace ClassifiedAds.API.Exceptions;

public class MetadataTypeNotFoundException(string message) : BaseException(StatusCodes.Status404NotFound, message);