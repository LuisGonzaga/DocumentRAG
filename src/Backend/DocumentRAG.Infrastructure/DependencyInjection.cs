using DocumentRAG.Application.Abstractions;
using DocumentRAG.Infrastructure.Embeddings;
using DocumentRAG.Infrastructure.Persistence;
using DocumentRAG.Infrastructure.Processing;
using DocumentRAG.Infrastructure.Storage;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Npgsql;

namespace DocumentRAG.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration,
        Action<IBusRegistrationConfigurator>? configureMassTransit = null)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is not configured.");

        var dataSourceBuilder = new NpgsqlDataSourceBuilder(connectionString);
        dataSourceBuilder.UseVector();
        var dataSource = dataSourceBuilder.Build();

        services.AddSingleton(dataSource);
        services.AddDbContext<DocumentRagDbContext>(options =>
            options.UseNpgsql(dataSource, npgsql =>
            {
                npgsql.UseVector();
                npgsql.MigrationsAssembly(typeof(DocumentRagDbContext).Assembly.FullName);
            }));

        services.AddSingleton<IFileStorageService, LocalFileStorageService>();

        services.AddScoped<IDocumentTextExtractor, DocumentTextExtractor>();
        services.AddScoped<ITextChunker, SlidingWindowTextChunker>();

        services.Configure<EmbeddingsOptions>(
            configuration.GetSection(EmbeddingsOptions.SectionName));

        services.AddOptions<EmbeddingsOptions>()
            .Validate(o => o.Dimensions > 0, "Embeddings:Dimensions must be greater than zero.")
            .ValidateOnStart();

        services.AddHttpClient<IEmbeddingGenerator, OllamaEmbeddingGenerator>((sp, client) =>
        {
            var opts = sp.GetRequiredService<IOptions<EmbeddingsOptions>>().Value;
            client.BaseAddress = new Uri(opts.BaseUrl);
            client.Timeout = TimeSpan.FromSeconds(opts.TimeoutSeconds);
        });

        services.AddMassTransit(bus =>
        {
            bus.SetKebabCaseEndpointNameFormatter();
            configureMassTransit?.Invoke(bus);

            bus.UsingRabbitMq((context, cfg) =>
            {
                var host = configuration["RabbitMq:Host"] ?? "localhost";
                var virtualHost = configuration["RabbitMq:VirtualHost"] ?? "/";
                var username = configuration["RabbitMq:Username"] ?? "guest";
                var password = configuration["RabbitMq:Password"] ?? "guest";

                cfg.Host(host, virtualHost, h =>
                {
                    h.Username(username);
                    h.Password(password);
                });

                cfg.ConfigureEndpoints(context);
            });
        });

        return services;
    }
}