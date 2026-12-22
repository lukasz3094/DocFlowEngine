using DocFlow.Domain.Entites;

namespace DocFlow.Application.Common.Interfaces;

public interface IDocumentRepository
{
	Task<Guid?> FindIdByContentHashAsync(string contentHash, CancellationToken ct = default);
	void Add(Document document);
	void AddAuditLog(AuditLog log);
	void ClearTracking();
	bool IsUniqueConstraintViolation(Exception ex);
}
