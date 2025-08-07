namespace SadeceMotor.Shared.Interfaces;

public interface ISoftDelete
{
    string? DeletedBy { get; set; }
    DateTime? DeletedUtc { get; set; }
}