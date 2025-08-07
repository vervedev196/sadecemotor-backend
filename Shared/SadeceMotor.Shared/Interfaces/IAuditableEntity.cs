namespace SadeceMotor.Shared.Interfaces;

public interface IAuditableEntity
{
    string CreatedBy { get; set; }
    DateTime CreatedUtc { get; set; }

    string ModifiedBy { get; set; }
    DateTime? ModifiedUtc { get; set; }
}