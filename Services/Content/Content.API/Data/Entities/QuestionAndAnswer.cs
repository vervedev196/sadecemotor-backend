using Content.API.Enums;
using Microsoft.VisualBasic;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Content.API.Data.Entities;

public class QuestionAndAnswer : Entity
{
    public Guid QuestionAndAnswerId { get; protected set; }
    public string Question { get; protected set; }
    public string Answer { get; protected set; }
    public int ListingOrder { get; protected set; }
    public bool ShowOnHomepage { get; protected set; }
    public QuestionAnswerStatusType Status { get; protected set; }
    public QuestionAnswerModuleType ModuleType { get; protected set; }

    private QuestionAndAnswer()
    {
    }

    public QuestionAndAnswer(string question, string answer, int listingOrder, QuestionAnswerStatusType status, bool showOnHomepage, QuestionAnswerModuleType moduleType, string createdBy)
    {
        QuestionAndAnswerId = Guid.NewGuid();
        Question = question;
        Answer = answer;
        ListingOrder = listingOrder;
        ShowOnHomepage = showOnHomepage;
        Status = status;
        ModuleType = moduleType;

        CreatedBy = createdBy;
        CreatedUtc = DateTime.Now;
    }

    public void Update(string question, string answer, int listingOrder, QuestionAnswerStatusType status, bool showOnHomepage, QuestionAnswerModuleType moduleType, string modifiedBy)
    {
        Question = question;
        Answer = answer;
        ListingOrder = listingOrder;
        ShowOnHomepage = showOnHomepage;
        Status = status;
        ModuleType = moduleType;

        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }

    public void Delete(string deletedBy)
    {
        DeletedBy = deletedBy;
        DeletedUtc = DateTime.UtcNow;
    }
}