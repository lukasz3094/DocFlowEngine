using DocFlow.Contracts.Documents.Events;
using Microsoft.Extensions.Logging;

namespace DocFlow.Worker.Handlers;

public sealed class DocumentUploadedHandler
{
	public Task Handle(
		DocumentUploadedEvent message,
		ILogger<DocumentUploadedHandler> logger,
		CancellationToken ct)
	{
		logger.LogInformation(
			"Worker odebrał DocumentUploadedEvent: DocumentId={DocumentId}, File={FileName}, CorrelationId={CorrelationId}",
			message.DocumentId,
			message.FileName,
			message.CorrelationId);

		return Task.CompletedTask;
	}
}
