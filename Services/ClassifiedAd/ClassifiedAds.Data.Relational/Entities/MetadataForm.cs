using ClassifiedAds.Data.Relational.ValueObjects;
using ClassifiedAds.Data.Relational.Enums;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Entities;

public class MetadataForm : Entity
{
    public Guid MetadataFormId { get; protected set; }
    public Guid MetadataTypeId { get; protected set; }
    public Guid CategoryId { get; protected set; }
    public MetadataFormType FormType { get; protected set; }
    public ControlType ControlType { get; protected set; }
    public int Order { get; protected set; }
    public string Label { get; protected set; }
    public string? Mask { get; protected set; }
    public MaskType MaskType { get; protected set; }
    public string Placeholder { get; protected set; }
    public bool MultipleSelection { get; protected set; }
    public bool Required { get; protected set; }
    public bool Filterable { get; protected set; }
    public List<MetadataFormValidation> ValidationRules { get; protected set; }

    public virtual MetadataType MetadataType { get; set; }
    public virtual Category Category { get; set; }

    private MetadataForm()
    {
    }

    public MetadataForm(Guid metadataTypeId, Guid categoryId, int order, string label, string placeholder,
        MetadataFormType formType, ControlType controlType, bool multipleSelection, bool required, bool filterable)
    {
        MetadataFormId = Guid.NewGuid();
        MetadataTypeId = metadataTypeId;
        Order = order;
        Label = label;
        FormType = formType;
        ControlType = controlType;
        CategoryId = categoryId;
        Required = required;
        Placeholder = placeholder;
        MultipleSelection = multipleSelection;
        Filterable = filterable;
        ValidationRules = new List<MetadataFormValidation>();
    }
    
    public MetadataForm(Guid metadataTypeId, Guid categoryId, int order, string label, string placeholder,
        MetadataFormType formType, ControlType controlType, bool multipleSelection, bool required, bool filterable, string createdBy)
    {
        MetadataFormId = Guid.NewGuid();
        MetadataTypeId = metadataTypeId;
        Order = order;
        Label = label;
        FormType = formType;
        ControlType = controlType;
        CategoryId = categoryId;
        Required = required;
        Placeholder = placeholder;
        MultipleSelection = multipleSelection;
        Filterable = filterable;
        ValidationRules = new List<MetadataFormValidation>();
        CreatedBy = createdBy;
        CreatedUtc = DateTime.UtcNow;
    }

    public MetadataForm(Guid metadataFormId, Guid metadataTypeId, Guid categoryId, int order, string label,
        string placeholder,
        MetadataFormType formType, ControlType controlType, bool multipleSelection, bool required,
        bool filterable) : this(metadataTypeId,
        categoryId, order, label, placeholder, formType, controlType, multipleSelection, required, filterable)
    {
        MetadataFormId = metadataFormId;
    }

    public void ChangeFormType(MetadataFormType formType)
    {
        FormType = formType;
    }

    public void ChangeControlType(ControlType controlType)
    {
        ControlType = controlType;
    }

    public void AddValidationRule(List<MetadataFormValidation> validationRule)
    {
        ValidationRules = validationRule;
    }

    public void ChangeOrder(int order)
    {
        Order = order;
    }

    public void ChangeFilterableStatus(bool filterable)
    {
        Filterable = filterable;
    }

    public void ChangeMask(string mask, MaskType maskType)
    {
        Mask = mask;
        MaskType = maskType;
    }

    public void ChangeLabel(string label)
    {
        Label = label;
    }

    public void ChangePlaceholder(string placeholder)
    {
        Placeholder = placeholder;
    }

    public void ChangeMultipleSelection(bool multipleSelection)
    {
        MultipleSelection = multipleSelection;
    }

    public void ChangeRequired(bool required)
    {
        Required = required;
    }

    public void ChangeFilterable(bool filterable)
    {
        Filterable = filterable;
    }

    public void Update(string mask, MaskType maskType, int order, string label, string placeholder,
        MetadataFormType formType, ControlType controlType, bool multipleSelection, bool required, bool filterable,
        List<MetadataFormValidation> validationRules)
    {
        Mask = mask;
        MaskType = maskType;
        Order = order;
        Label = label;
        Placeholder = placeholder;
        FormType = formType;
        ControlType = controlType;
        MultipleSelection = multipleSelection;
        Required = required;
        Filterable = filterable;
        ValidationRules = validationRules;
    }
}