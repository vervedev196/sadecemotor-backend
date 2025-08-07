using SadeceMotor.Shared.Exceptions;

namespace Marketplace.API.Exceptions.AytemizExceptions;

public class AccountNotFoundException(string message) : BaseException(StatusCodes.Status404NotFound, message);