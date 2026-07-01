using ZettaCloudWorker;
using Microsoft.Extensions.Logging;

var builder = Host.CreateApplicationBuilder(args);

// Configuração do Log Estruturado
builder.Logging.ClearProviders();
builder.Logging.AddConsole(); // Mantém o log no console para debug local

builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();