
using Microsoft.AspNetCore.Http;

namespace SadeceMotor.Shared.Exceptions.GoogleReCaptchaExtensions
{
    public class GoogleReCaptchaNotSuccessException(string message) : BaseException(StatusCodes.Status400BadRequest, message)
    {
    }
}
