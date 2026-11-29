using DocumentRAG.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DocumentRAG.Infrastructure.Persistence;

public sealed class DocumentRagDbContext(DbContextOptions<DocumentRagDbContext> options) : DbContext(options)
{
    public DbSet<Document> Documents => Set<Document>();
    public DbSet<DocumentChunk> DocumentChunks => Set<DocumentChunk>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasPostgresExtension("vector");

        modelBuilder.Entity<Document>(entity =>
        {
            entity.ToTable("documents");
            entity.HasKey(d => d.Id);

            entity.Property(d => d.FileName).HasMaxLength(512).IsRequired();
            entity.Property(d => d.StoragePath).HasMaxLength(1024).IsRequired();
            entity.Property(d => d.ContentType).HasMaxLength(128).IsRequired();
            entity.Property(d => d.Status).HasConversion<string>().HasMaxLength(32);
            entity.Property(d => d.ErrorMessage).HasMaxLength(4000);

            entity.HasIndex(d => d.Status);
            entity.HasIndex(d => d.CreatedAtUtc);

            entity.HasMany(d => d.Chunks)
                .WithOne(c => c.Document)
                .HasForeignKey(c => c.DocumentId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<DocumentChunk>(entity =>
        {
            entity.ToTable("document_chunks");
            entity.HasKey(c => c.Id);

            entity.Property(c => c.Content).IsRequired();
            entity.Property(c => c.Embedding).HasColumnType("vector(768)");

            entity.HasIndex(c => new { c.DocumentId, c.ChunkIndex }).IsUnique();
            entity.HasIndex(c => c.Embedding)
                .HasMethod("hnsw")
                .HasOperators("vector_cosine_ops");
        });
    }
}
