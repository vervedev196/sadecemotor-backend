using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Entities;

public class MotorcycleEditorReview : Entity
{
    public Guid MotorcycleEditorReviewId { get; protected set; }
    public Guid MotorcycleId { get; protected set; }
    public string EditorFullname { get; protected set; }
    public string ReviewText { get; protected set; }
    public double Rate { get; protected set; }
    
    public Motorcycle Motorcycle { get; protected set; }
}