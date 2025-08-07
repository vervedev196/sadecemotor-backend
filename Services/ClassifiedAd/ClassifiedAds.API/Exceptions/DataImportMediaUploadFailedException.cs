using SadeceMotor.Shared.Exceptions;

namespace ClassifiedAds.API.Exceptions;

public class DataImportMediaUploadFailedException(string message) : BaseException(StatusCodes.Status500InternalServerError, message);