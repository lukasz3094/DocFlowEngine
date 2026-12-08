using System;
using System.ComponentModel.DataAnnotations;
using NpgsqlTypes;

namespace DocFlow.Domain.Entites;

public class Document
{
	public Guid Id { get; set; }
	public string FileName { get; set; } = string.Empty;
	public string ContentHash { get; set; } = string.Empty;
	public string RawContent { get; set; } = string.Empty;
	public NpgsqlTsVector? SearchVector { get; set; }
	public long? WordCount { get; set; }
	public DocumentStatus Status { get; set; } = DocumentStatus.Pending;
	public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
	public DateTime? ProcessedAt { get; set; }
}
