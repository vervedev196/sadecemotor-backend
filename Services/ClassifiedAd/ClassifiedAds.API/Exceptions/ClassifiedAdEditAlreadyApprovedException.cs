using SadeceMotor.Shared.Exceptions;

namespace ClassifiedAds.API.Exceptions;

public class ClassifiedAdEditAlreadyApprovedException(string message) : BaseException(StatusCodes.Status400BadRequest, message);