using SadeceMotor.Shared.Exceptions;

namespace Content.API.Exceptions;

public class QuestionAndAnswerNotFoundException(string message) : BaseException(StatusCodes.Status404NotFound, message);