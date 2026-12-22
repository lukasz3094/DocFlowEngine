using System;
using DocFlow.Domain.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocFlow.Infrastructure.Data.Configurations;

public class DocumentConfiguration : IEntityTypeConfiguration<Document>
{
    public void Configure(EntityTypeBuilder<Document> builder)
    {
        builder.Property(d => d.ContentHash)
            .HasMaxLength(64);

        builder.HasIndex(d => d.ContentHash)
            .IsUnique();

        builder.HasIndex(d => d.SearchVector)
            .HasMethod("GIN");

        builder.Property(d => d.Status)
            .HasConversion<string>()
            .HasMaxLength(20);
    }
}
