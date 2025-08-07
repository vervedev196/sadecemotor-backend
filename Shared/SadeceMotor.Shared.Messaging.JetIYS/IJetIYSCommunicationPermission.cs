namespace SadeceMotor.Shared.Messaging.JetIYS;

public interface IJetIYSCommunicationPermission
{
    Task<ConsentsResponse?> Register(ConsentsRequest consents, CancellationToken cancellationToken = default);
    Task<ConsentReportResponse?> GetReport(string referenceNumber, CancellationToken cancellationToken = default);
}