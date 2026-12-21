using System.Security.Cryptography;
using System.Text;
using DocFlow.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using DocFlow.Domain.Entites;

namespace DocFlow.Application.Documents;

public class DocumentService(IAppDbContext db)
{
    public async Task<(bool IsDuplicate, Guid DocumentId)> CreateAsync(
        CreateDocumentRequest request,
        string correlationId,
        CancellationToken ct = default)
    {
        // 1. Compute SHA-256 hex hash (64 uppercase chars) from UTF-8 content
        byte[] hashBytes = SHA256.HashData(Encoding.UTF8.GetBytes(request.Content));
        string contentHash = Convert.ToHexString(hashBytes);

        // 2. Check if a document with this ContentHash already exists
        var existingId = await db.Documents
            .AsNoTracking()
            .Where(d => d.ContentHash == contentHash)
            .Select(d => (Guid?)d.Id)
            .FirstOrDefaultAsync(ct);

        if (existingId.HasValue)
        {
            db.AuditLogs.Add(new AuditLog
            {
                Id = Guid.NewGuid(),
                Action = DocumentAction.DuplicateRejected,
                CorrelationId = correlationId,
                DocumentId = existingId.Value
            });
            await db.SaveChangesAsync(ct);

            return (IsDuplicate: true, DocumentId: existingId.Value);
        }

        // 3. Create new Document + AuditLog in a single PostgreSQL transaction
        var document = new Document
        {
            Id = Guid.NewGuid(),
            FileName = request.FileName,
            RawContent = request.Content,
            ContentHash = contentHash,
            Status = DocumentStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };

        db.Documents.Add(document);
        db.AuditLogs.Add(new AuditLog
        {
            Id = Guid.NewGuid(),
            Action = DocumentAction.Uploaded,
            CorrelationId = correlationId,
            DocumentId = document.Id
        });

        try
        {
            await db.SaveChangesAsync(ct);
            return (IsDuplicate: false, DocumentId: document.Id);
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: "23505" })
        {
            // Concurrent duplicate safety: another request inserted the same hash at the exact same moment
            db.ChangeTracker.Clear();

            var concurrentDocId = await db.Documents
                .AsNoTracking()
                .Where(d => d.ContentHash == contentHash)
                .Select(d => d.Id)
                .FirstAsync(ct);

            db.AuditLogs.Add(new AuditLog
            {
                Id = Guid.NewGuid(),
                Action = DocumentAction.DuplicateRejected,
                CorrelationId = correlationId,
                DocumentId = concurrentDocId
            });
            await db.SaveChangesAsync(ct);

            return (IsDuplicate: true, DocumentId: concurrentDocId);
        }
    }
}
