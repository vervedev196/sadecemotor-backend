using Microsoft.AspNetCore.Http;
using SadeceMotor.Shared.Exceptions;

namespace SadeceMotor.Shared.Messaging.JetIYS;

public class IysException(string message) : BaseException(StatusCodes.Status400BadRequest, message);