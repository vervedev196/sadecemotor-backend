using SadeceMotor.Shared.Exceptions;

namespace Social.API.Exceptions;

public class OwnerAccountCannotRejectHimselfException(string message) : BaseException(StatusCodes.Status403Forbidden, message);