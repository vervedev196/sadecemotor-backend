using SadeceMotor.Shared.Exceptions;

namespace ClassifiedAds.API.Exceptions;

public class MotorcycleMetadataTypeValuesNotFoundException(string message) : BaseException(StatusCodes.Status404NotFound, message);
public class MotorcycleMetadataTypeValuesAlreadyExistsException(string message) : BaseException(StatusCodes.Status409Conflict, message);