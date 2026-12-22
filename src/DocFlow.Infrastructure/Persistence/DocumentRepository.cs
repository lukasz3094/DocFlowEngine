using DocFlow.Application.Common.Interfaces;
using DocFlow.Domain.Entites;
using DocFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace DocFlow.Infrastructure.Persistence;

public sealed class DocumentRepository(AppDbContext db) : IDocumentRepository
{
	public Task<Guid?> FindIdByContentHashAsync(string contentHash, CancellationToken ct = default)
		=> db.Documents
			.AsNoTracking()
			.Where(d => d.ContentHash == contentHash)
			.Select(d => (Guid?)d.Id)
			.FirstOrDefaultAsync(ct);

	public void Add(Document document) => db.Documents.Add(document);

	public void AddAuditLog(AuditLog log) => db.AuditLogs.Add(log);

	public void ClearTracking() => db.ChangeTracker.Clear();

	public bool IsUniqueConstraintViolation(Exception ex)
		=> ex is DbUpdateException { InnerException: PostgresException { SqlState: "23505" } };
}
