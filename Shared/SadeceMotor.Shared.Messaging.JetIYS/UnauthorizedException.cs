using Microsoft.AspNetCore.Http;
using SadeceMotor.Shared.Exceptions;

namespace SadeceMotor.Shared.Messaging.JetIYS;

public class UnauthorizedException(string message) : BaseException(StatusCodes.Status401Unauthorized, message);