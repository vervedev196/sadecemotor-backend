using Microsoft.AspNetCore.Http;

namespace SadeceMotor.Shared.Exceptions.GoogleReCaptchaExtensions
{
    public class GoogleReCaptchaStatusCodeException(string message) : BaseException(StatusCodes.Status400BadRequest, message)
    {
    }
}
