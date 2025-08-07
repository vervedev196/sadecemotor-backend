using SadeceMotor.Shared.Exceptions;

namespace Identity.API.Exceptions;

public class LoginProviderNotAcceptable(string message) : BaseException(StatusCodes.Status406NotAcceptable, message);