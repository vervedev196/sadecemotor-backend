using SadeceMotor.Shared.Exceptions;

namespace Marketplace.API.Exceptions;

public class OpportunityCategoryCampaignConflictException(string message) : BaseException(StatusCodes.Status409Conflict, message);
