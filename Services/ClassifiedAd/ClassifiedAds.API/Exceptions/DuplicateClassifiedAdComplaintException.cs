using SadeceMotor.Shared.Exceptions;

namespace ClassifiedAds.API.Exceptions;

public class DuplicateClassifiedAdComplaintException(string message) : BaseException(StatusCodes.Status409Conflict, message);