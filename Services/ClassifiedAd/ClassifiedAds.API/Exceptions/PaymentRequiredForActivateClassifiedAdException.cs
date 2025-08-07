using SadeceMotor.Shared.Exceptions;

namespace ClassifiedAds.API.Exceptions;

public class PaymentRequiredForActivateClassifiedAdException(string message) : BaseException(StatusCodes.Status402PaymentRequired, message);