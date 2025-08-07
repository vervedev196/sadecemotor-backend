using SadeceMotor.Shared.Exceptions;

namespace Social.API.Exceptions;

public class PostLikeException(string message) : BaseException(StatusCodes.Status406NotAcceptable, message);