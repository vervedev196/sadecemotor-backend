using Microsoft.AspNetCore.Http;

namespace SadeceMotor.Shared.Exceptions.GoogleReCaptchaExtensions
{
    public class GoogleReCaptchaUnhandledException(string message) : BaseException(StatusCodes.Status400BadRequest, message)
    {
    }
}
