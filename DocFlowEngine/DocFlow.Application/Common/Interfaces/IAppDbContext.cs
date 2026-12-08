using System;
using DocFlow.Domain.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace DocFlow.Application.Common.Interfaces;

public interface IAppDbContext
{
    DbSet<Document> Documents { get; }
    DbSet<AuditLog> AuditLogs { get; }
	ChangeTracker ChangeTracker { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
