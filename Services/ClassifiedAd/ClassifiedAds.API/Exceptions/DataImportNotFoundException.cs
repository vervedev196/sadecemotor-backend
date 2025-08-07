using SadeceMotor.Shared.Exceptions;

namespace ClassifiedAds.API.Exceptions;

public class DataImportNotFoundException(string message) : BaseException(StatusCodes.Status404NotFound, message);