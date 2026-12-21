using System.ComponentModel.DataAnnotations;
using static System.DateTime;

namespace DocFlow.Domain.Entites;

public class AuditLog
{
	public Guid Id { get; set; }
	public DocumentAction Action { get; set; } = DocumentAction.Uploaded;
	[MaxLength(64)]
	public string CorrelationId { get; set; } = string.Empty;
	public DateTime OccuredAt { get; set; } = DateTime.UtcNow;


	public Guid DocumentId { get; set; }
	public Document Document { get; set; } = null!;
}
