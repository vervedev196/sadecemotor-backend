using SadeceMotor.Shared.Exceptions;

namespace Identity.API.Exceptions;

public class UploadFileContentNotAcceptableException(string message) : BaseException(StatusCodes.Status406NotAcceptable, message);