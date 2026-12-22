using System.Security.Cryptography;
using System.Text;
using DocFlow.Application.Common.Interfaces;
using DocFlow.Contracts.Documents.Events;
using DocFlow.Domain.Entites;

namespace DocFlow.Application.Documents;

public class DocumentService(IDocumentRepository repository, IOutbox outbox)
{
	public async Task<(bool IsDuplicate, Guid DocumentId)> CreateAsync(
		CreateDocumentRequest request,
		string correlationId,
		CancellationToken ct = default)
	{
		byte[] hashBytes = SHA256.HashData(Encoding.UTF8.GetBytes(request.Content));
		string contentHash = Convert.ToHexString(hashBytes);

		var existingId = await repository.FindIdByContentHashAsync(contentHash, ct);
		if (existingId.HasValue)
		{
			repository.AddAuditLog(new AuditLog
			{
				Id = Guid.NewGuid(),
				Action = DocumentAction.DuplicateRejected,
				CorrelationId = correlationId,
				DocumentId = existingId.Value
			});
			await outbox.SaveChangesAndFlushAsync(ct);

			return (IsDuplicate: true, DocumentId: existingId.Value);
		}

		var document = new Document
		{
			Id = Guid.NewGuid(),
			FileName = request.FileName,
			RawContent = request.Content,
			ContentHash = contentHash,
			Status = DocumentStatus.Pending,
			CreatedAt = DateTime.UtcNow
		};

		repository.Add(document);
		repository.AddAuditLog(new AuditLog
		{
			Id = Guid.NewGuid(),
			Action = DocumentAction.Uploaded,
			CorrelationId = correlationId,
			DocumentId = document.Id
		});

		await outbox.PublishAsync(new DocumentUploadedEvent(
			document.Id,
			document.FileName,
			correlationId,
			DateTimeOffset.UtcNow));

		try
		{
			await outbox.SaveChangesAndFlushAsync(ct);
			return (IsDuplicate: false, DocumentId: document.Id);
		}
		catch (Exception ex) when (repository.IsUniqueConstraintViolation(ex))
		{
			repository.ClearTracking();

			var concurrentDocId = (await repository.FindIdByContentHashAsync(contentHash, ct))!.Value;
			repository.AddAuditLog(new AuditLog
			{
				Id = Guid.NewGuid(),
				Action = DocumentAction.DuplicateRejected,
				CorrelationId = correlationId,
				DocumentId = concurrentDocId
			});
			await outbox.SaveChangesAndFlushAsync(ct);

			return (IsDuplicate: true, DocumentId: concurrentDocId);
		}
	}
}
