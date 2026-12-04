using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.IO;

namespace DocumentRAG.IntegrationTests;

public sealed class IntegrationTestFactory : WebApplicationFactory<Program>
{
    private readonly string _tempStoragePath = Path.Combine(
        Path.GetTempPath(),
        "DocumentRAG_IntegrationTests",
        Path.GetRandomFileName());

    private Dictionary<string, string?> BuildSettings() => new()
    {
        ["ConnectionStrings:DefaultConnection"] = "Host=localhost;Port=5432;Database=documentrag_db;Username=documentrag;Password=documentrag_dev_pwd",
        ["RabbitMq:Host"] = "localhost",
        ["RabbitMq:VirtualHost"] = "/",
        ["RabbitMq:Username"] = "guest",
        ["RabbitMq:Password"] = "guest",
        ["Storage:LocalPath"] = _tempStoragePath,
        ["Embeddings:Provider"] = "Ollama",
        ["Embeddings:BaseUrl"] = "http://localhost:11434",
        ["Embeddings:Model"] = "nomic-embed-text",
        ["Embeddings:Dimensions"] = "768",
        ["Embeddings:TimeoutSeconds"] = "60"
    };

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        foreach (var setting in BuildSettings())
        {
            if (setting.Value is not null)
            {
                builder.UseSetting(setting.Key, setting.Value);
            }
        }

        builder.ConfigureAppConfiguration((_, configBuilder) =>
        {
            configBuilder.AddInMemoryCollection(BuildSettings());
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);

        if (disposing && Directory.Exists(_tempStoragePath))
        {
            Directory.Delete(_tempStoragePath, recursive: true);
        }
    }
}
