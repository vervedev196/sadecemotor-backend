namespace SadeceMotor.Shared.Interfaces;

public interface ICacheableRequest
{
    bool Bypassed { get; }
    string Key { get; }
    TimeSpan? Expiration { get; set; }
    TimeSpan? AbsoluteExpirationRelativeToNow { get; }
}