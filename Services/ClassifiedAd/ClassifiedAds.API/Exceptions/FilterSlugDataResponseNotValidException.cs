using SadeceMotor.Shared.Exceptions;

namespace ClassifiedAds.API.Exceptions;

public class FilterSlugDataResponseNotValidException(string message) : BaseException(StatusCodes.Status500InternalServerError, message);