namespace DocFlow.Contracts.Documents.Events;

public sealed record DocumentUploadedEvent(
	Guid DocumentId,
	string FileName,
	string CorrelationId,
	DateTimeOffset UploadedAtUtc);
