using SadeceMotor.Shared.Exceptions;

namespace Social.API.Exceptions;

public class DuplicateEventComplaintException(string message) : BaseException(StatusCodes.Status409Conflict, message);