using Microsoft.EntityFrameworkCore;
using OpenTelemetry.Exporter;
using OpenTelemetry.Logs;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using ZiGi.CMS.CleanerWorker;
using ZiGi.CMS.Data;
using ZiGi.CMS.Services;

var builder = Host.CreateApplicationBuilder(args);
string dbConnection = builder.Configuration.GetValue<string>("ConnectionStrings:ContentContext") ?? throw new KeyNotFoundException("Database connection was not provided.");
string? logsEndpoint = builder.Configuration.GetValue<string>("Telemetry:LogsExportEndpoint"),
        metricsEndpoint = builder.Configuration.GetValue<string>("Telemetry:MetricsExportEndpoint");

// TELEMETRY SETUP - if provided in configuration
if (logsEndpoint != null || metricsEndpoint != null)
        builder.AddOpenTelemetry()
                .ConfigureResource(config =>
                {
                        config.AddService(
                                builder.Environment.ApplicationName,
                                builder.Environment.EnvironmentName
                        );
                })
                .WithLogging(conf =>
                {
                        if (logsEndpoint != null)
                                conf.AddOtlpExporter(exporterOpts =>
                                {
                                        exporterOpts.Protocol = OtlpExportProtocol.HttpProtobuf;
                                        exporterOpts.Endpoint = new Uri(logsEndpoint);
                                });
                })
                .WithMetrics(conf =>
                {
                        if (metricsEndpoint != null)
                        {
                                conf.AddAspNetCoreInstrumentation();
                                conf.AddOtlpExporter(exporterOpts =>
                                {
                                        exporterOpts.Protocol = OtlpExportProtocol.HttpProtobuf;
                                        exporterOpts.Endpoint = new Uri(metricsEndpoint);
                                });
                        }
                });

builder.Services.AddDbContextFactory<ContentContext>(opts=>opts.UseNpgsql(dbConnection));
builder.Services.AddScoped<ContentContext>(x => x.GetService<IDbContextFactory<ContentContext>>()!.CreateDbContext());
builder.Services.AddScoped<ISystemVariableService, DbSystemVariableService>();
builder.Services.AddScoped<IMediaDeletionService, LocalFileMediaDeletionService>();

builder.Services.AddHostedService<CleanerWorker>();

var host = builder.Build();
host.Run();