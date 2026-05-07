using backend_lab18.Metrics;
using OpenTelemetry.Metrics;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddSingleton<AppMetrics>();

builder.Services.AddOpenTelemetry().WithMetrics(metrics =>
{
    metrics
    // http запросы + время ответа
    .AddAspNetCoreInstrumentation()
    // исходящие http реквесты
    .AddHttpClientInstrumentation()
    // gc + память
    .AddRuntimeInstrumentation()
    // cpu + ram
    .AddProcessInstrumentation()
    // метрики приложения
    .AddMeter(AppMetrics.MeterName)
    // прометеус
    .AddPrometheusExporter();

});

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

app.UseRouting();
app.MapControllers();

// /metrics эндпоинт 
app.MapPrometheusScrapingEndpoint();

app.Run();

