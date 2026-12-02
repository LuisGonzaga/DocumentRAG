using System.Reflection;
using DocumentRAG.Infrastructure;
using DocumentRAG.Worker;
using MassTransit;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddInfrastructure(
    builder.Configuration,
    bus => bus.AddConsumers(Assembly.GetExecutingAssembly()));

builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();
