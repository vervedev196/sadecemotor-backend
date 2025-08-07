using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using SadeceMotor.Shared.Constants;
using SadeceMotor.Shared.Exceptions.GoogleReCaptchaExtensions;
using System.Net;
using System.Text;

namespace SadeceMotor.Shared.Services
{
    public interface IGoogleReCaptchaService
    {
        Task<GoogleReCaptchaResponse> GoogleReCaptchaCheck(string? reCaptchaToken, string expectedAction,
            double expectedScore);
    }

    public class GoogleReCaptchaService(
        IHttpClientFactory httpClientFactory,
        IConfiguration configuration,
        IHttpContextAccessor httpContextAccessor) : IGoogleReCaptchaService
    {
        private readonly string? secretKey = configuration.GetValue<string>("GoogleReCAPTCHA:SecretKey");

        public async Task<GoogleReCaptchaResponse> GoogleReCaptchaCheck(string? reCaptchaToken, string expectedAction,
            double expectedScore)
        {
            var response = new GoogleReCaptchaResponse();
            response.Detail = new GoogleReCaptchaDetailResponse();

            string? siteKey = GetClientId();
            
            // TODO: Should be removed
            if (string.IsNullOrWhiteSpace(reCaptchaToken))
            {
                response.HasPassed = true;
                return response;
            }

            if (string.IsNullOrWhiteSpace(secretKey) || string.IsNullOrWhiteSpace(siteKey))
            {
                throw new GoogleReCaptchaNullValueException(ErrorMessage.GoogleReCaptchaNullValue);
            }

            if (string.IsNullOrWhiteSpace(reCaptchaToken))
            {
                throw new GoogleReCaptchaNullValueException(ErrorMessage.GoogleReCaptchaNullValue);
            }

            var httpClient = httpClientFactory.CreateClient();

            var url =
                $"https://recaptchaenterprise.googleapis.com/v1/projects/sadece-motor-6ae78/assessments?key={secretKey}";

            var payload = new GoogleReCaptchaEvent()
            {
                @event = new GoogleReCaptchaEventRequest()
                {
                    siteKey = configuration.GetValue<string>($"GoogleReCAPTCHA:{siteKey}"),
                    token = reCaptchaToken
                }
            };

            var json = JsonConvert.SerializeObject(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var httpClientResponse = await httpClient.PostAsync(url, content);

            if (httpClientResponse.StatusCode != HttpStatusCode.OK)
            {
                throw new GoogleReCaptchaStatusCodeException(ErrorMessage.GoogleReCaptchaStatusCode);
            }

            string reCaptchaJsonResult = await httpClientResponse.Content.ReadAsStringAsync().ConfigureAwait(false);

            if (string.IsNullOrWhiteSpace(reCaptchaJsonResult))
            {
                throw new GoogleReCaptchaNullValueException(ErrorMessage.GoogleReCaptchaNullValue);
            }

            var reCaptchaResponse = JsonConvert.DeserializeObject<GoogleReCaptchaDetailResponse>(reCaptchaJsonResult);

            if (reCaptchaResponse == null)
            {
                throw new GoogleReCaptchaNullValueException(ErrorMessage.GoogleReCaptchaNullValue);
            }

            if (!reCaptchaResponse.tokenProperties.valid)
            {
                throw new GoogleReCaptchaNotSuccessException(ErrorMessage.GoogleReCaptchaNotSuccess);
            }

            //if (reCaptchaResponse.tokenProperties.action.ToLower() != expectedAction.ToLower())
            //{
            //    throw new GoogleReCaptchaActionException(ErrorMessage.GoogleReCaptchaActionError);
            //}

            if (reCaptchaResponse.riskAnalysis.score < expectedScore)
            {
                throw new GoogleReCaptchaScoreException(ErrorMessage.GoogleReCaptchaScoreIsLowError);
            }

            else
            {
                response.Detail = reCaptchaResponse;
                response.HasPassed = true;
                return response;
            }
        }

        private string? GetClientId()
        {
            var deviceType = httpContextAccessor.HttpContext!.Request.Headers["x-client-type"].ToString();
            return deviceType switch
            {
                "ios" => "IOSKey",
                "web" => "WebKey",
                "android" => "AndroidKey",
                "cms" => "CMSKey",
                _ => ""
            };
        }
    }

    public class GoogleReCaptchaEvent
    {
        public GoogleReCaptchaEventRequest @event { get; set; }
    }

    public class GoogleReCaptchaEventRequest
    {
        public string? token { get; set; }
        public string? siteKey { get; set; }
    }

    public class GoogleReCaptchaDetailResponse
    {
        public RiskAnalysis riskAnalysis { get; set; }
        public TokenProperties tokenProperties { get; set; }
    }

    public class TokenProperties
    {
        public bool valid { get; set; }
        public string action { get; set; }
    }

    public class RiskAnalysis
    {
        public double score { get; set; }
    }

    public class GoogleReCaptchaResponse
    {
        public bool HasPassed { get; set; }
        public GoogleReCaptchaDetailResponse Detail { get; set; }
    }
}