using SadeceMotor.Shared.Exceptions;

namespace ClassifiedAds.API.Exceptions;

public class DataImportFileNameAlreadyExistException(string message) : BaseException(StatusCodes.Status409Conflict, message);
public class DataImportInvalidFileExtensionException(string message) : BaseException(StatusCodes.Status415UnsupportedMediaType, message);