using SadeceMotor.Shared.Exceptions;

namespace Identity.API.Exceptions;

public class AccountCannotChangeAfterEidsConfirmException(string message)
    : BaseException(StatusCodes.Status400BadRequest, message);