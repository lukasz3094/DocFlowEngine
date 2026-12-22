using DocFlow.Contracts.Documents.Events;
using DocFlow.Domain.Entites;
using DocFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DocFlow.Worker.Handlers;

public sealed class DocumentUploadedHandler
{
	public async Task Handle(
		DocumentUploadedEvent message,
		AppDbContext db,
		ILogger<DocumentUploadedHandler> logger,
		CancellationToken ct)
	{
		var document = await db.Documents
			.FirstOrDefaultAsync(d => d.Id == message.DocumentId, ct);

		if (document is null)
		{
			logger.LogWarning(
				"Document {DocumentId} not found in database (CorrelationId={CorrelationId})",
				message.DocumentId,
				message.CorrelationId);
			return;
		}

		// Idempotency guard: skip if already completed
		if (document.Status == DocumentStatus.Completed)
		{
			logger.LogInformation(
				"Document {DocumentId} already processed; skipping duplicate event",
				message.DocumentId);
			return;
		}

		document.Status = DocumentStatus.Completed;

		db.AuditLogs.Add(new AuditLog
		{
			Id = Guid.NewGuid(),
			Action = DocumentAction.Indexed,
			CorrelationId = message.CorrelationId,
			DocumentId = document.Id
		});

		logger.LogInformation(
			"Processed Document {DocumentId} ({FileName}), CorrelationId={CorrelationId}",
			message.DocumentId,
			message.FileName,
			message.CorrelationId);
	}
}