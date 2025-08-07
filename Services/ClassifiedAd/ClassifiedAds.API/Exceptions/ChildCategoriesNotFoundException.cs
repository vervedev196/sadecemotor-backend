using SadeceMotor.Shared.Exceptions;

namespace ClassifiedAds.API.Exceptions;

public class ChildCategoriesNotFoundException(string message) : BaseException(StatusCodes.Status404NotFound, message);