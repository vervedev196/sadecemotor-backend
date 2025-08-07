using SadeceMotor.Shared.Exceptions;

namespace ClassifiedAds.API.Exceptions;

public class ClassifiedAdAcceleratePackageNotFoundException(string message) : BaseException(StatusCodes.Status404NotFound, message);