using SadeceMotor.Shared.Exceptions;

namespace ClassifiedAds.API.Exceptions;

public class ClassifiedAdComplaintReasonTypeNotFoundException(string message) : BaseException(StatusCodes.Status404NotFound, message);