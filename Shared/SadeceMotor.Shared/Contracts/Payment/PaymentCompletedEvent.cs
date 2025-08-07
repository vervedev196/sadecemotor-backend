using SadeceMotor.Shared.Enums;

namespace SadeceMotor.Shared.Contracts.Payment;

public record PaymentCompletedEvent(
    Guid PaymentId,
    TransactionType TransactionType,
    Guid ModuleItemId, 
    List<Guid>? ModuleSubItemIds,
    List<Guid>? ModuleSubItemProductIds);
