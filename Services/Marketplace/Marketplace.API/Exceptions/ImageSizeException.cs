using SadeceMotor.Shared.Exceptions;

namespace Marketplace.API.Exceptions;

public class ImageSizeException(string message) : BaseException(StatusCodes.Status413PayloadTooLarge, message);