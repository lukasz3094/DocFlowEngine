namespace DocFlow.Contracts.Documents.Events;

public sealed record DocumentProcessingFailedEvent(
	Guid DocumentId,
	string FileName,
	string CorrelationId,
	string Reason,
	DateTimeOffset FailedAtUtc);
