using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Pgvector;

#nullable disable

namespace DocumentRAG.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261202011914_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterDatabase()
            .Annotation("Npgsql:PostgresExtension:vector", ",,");

        migrationBuilder.CreateTable(
            name: "documents",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                FileName = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: false),
                StoragePath = table.Column<string>(type: "character varying(1024)", maxLength: 1024, nullable: false),
                ContentType = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                FileSizeBytes = table.Column<long>(type: "bigint", nullable: false),
                Status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                ErrorMessage = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                ProcessedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_documents", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "document_chunks",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                DocumentId = table.Column<Guid>(type: "uuid", nullable: false),
                PageNumber = table.Column<int>(type: "integer", nullable: false),
                ChunkIndex = table.Column<int>(type: "integer", nullable: false),
                Content = table.Column<string>(type: "text", nullable: false),
                Embedding = table.Column<Vector>(type: "vector(768)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_document_chunks", x => x.Id);
                table.ForeignKey(
                    name: "FK_document_chunks_documents_DocumentId",
                    column: x => x.DocumentId,
                    principalTable: "documents",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_document_chunks_DocumentId_ChunkIndex",
            table: "document_chunks",
            columns: new[] { "DocumentId", "ChunkIndex" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_document_chunks_Embedding",
            table: "document_chunks",
            column: "Embedding")
            .Annotation("Npgsql:IndexMethod", "hnsw")
            .Annotation("Npgsql:IndexOperators", new[] { "vector_cosine_ops" });

        migrationBuilder.CreateIndex(
            name: "IX_documents_CreatedAtUtc",
            table: "documents",
            column: "CreatedAtUtc");

        migrationBuilder.CreateIndex(
            name: "IX_documents_Status",
            table: "documents",
            column: "Status");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "document_chunks");

        migrationBuilder.DropTable(
            name: "documents");

        migrationBuilder.AlterDatabase()
            .OldAnnotation("Npgsql:PostgresExtension:vector", ",,");
    }
}
