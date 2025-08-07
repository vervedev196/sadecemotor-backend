using SadeceMotor.Shared.Exceptions;

namespace Marketplace.API.Exceptions;

public class OpportunityCategoryCampaignNotFoundException(string message) : BaseException(StatusCodes.Status404NotFound, message);
