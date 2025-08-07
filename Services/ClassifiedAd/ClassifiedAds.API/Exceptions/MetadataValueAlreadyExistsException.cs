using SadeceMotor.Shared.Exceptions;

namespace ClassifiedAds.API.Exceptions;

public class MetadataValueAlreadyExistsException(string message) : BaseException(StatusCodes.Status409Conflict, message);