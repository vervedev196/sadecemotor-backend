using SadeceMotor.Shared.Exceptions;

namespace ClassifiedAds.API.Exceptions;

public class MetadataTypeAlreadyExistsException(string message) : BaseException(StatusCodes.Status409Conflict, message);