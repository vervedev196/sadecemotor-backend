using SadeceMotor.Shared.Exceptions;

namespace ClassifiedAds.API.Exceptions;

public class BrandHasModelsCanNotDeleteException(string message) : BaseException(StatusCodes.Status409Conflict, message);