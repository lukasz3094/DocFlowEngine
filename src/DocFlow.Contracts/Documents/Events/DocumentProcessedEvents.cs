namespace DocFlow.Contracts.Documents.Events;

public sealed record DocumentProcessedEvent(
	Guid DocumentId,
	string FileName,
	string CorrelationId,
	DateTimeOffset ProcessedAtUtc,
	long ProcessingDurationMs);
