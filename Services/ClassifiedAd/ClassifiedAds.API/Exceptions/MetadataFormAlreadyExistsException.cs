using SadeceMotor.Shared.Exceptions;

namespace ClassifiedAds.API.Exceptions;

public class MetadataFormAlreadyExistsException(string message) : BaseException(StatusCodes.Status409Conflict, message);

public class MetadataFormNotFoundException(string message) : BaseException(StatusCodes.Status409Conflict, message);

public class MetadataFormLabelDublicateException(string message)
    : BaseException(StatusCodes.Status409Conflict, message);