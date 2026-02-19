using IntegrationServicePOC.Handlers;
using IntegrationServicePOC.Messaging;
using IntegrationServicePOC.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure logging
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

// Register application services
builder.Services.AddSingleton<IMessageBus, InMemoryMessageBus>();
builder.Services.AddSingleton<IIntegrationStatusService, IntegrationStatusService>();

// Register HttpClient for IICS
builder.Services.AddHttpClient<IIicsClient, IicsClient>(client =>
{
    client.Timeout = TimeSpan.FromSeconds(30);
    client.DefaultRequestHeaders.Add("User-Agent", "IntegrationServicePOC/1.0");
});

// Register background service
builder.Services.AddHostedService<MemberIntegrationHandler>();

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseRouting();
app.MapControllers();

// Log application startup
var logger = app.Services.GetRequiredService<ILogger<Program>>();
logger.LogInformation("Integration Service POC started successfully at {Timestamp}", DateTime.UtcNow);

app.Run();
