using SadeceMotor.Shared.Exceptions;

namespace ClassifiedAds.API.Exceptions;

public class MetadataTypeGroupNotFoundException(string message) : BaseException(StatusCodes.Status404NotFound, message);
public class MetadataTypeGroupAlreadyExistsException(string message) : BaseException(StatusCodes.Status409Conflict, message);
public class MetadataTypeGroupIsUsingException(string message) : BaseException(StatusCodes.Status406NotAcceptable, message);