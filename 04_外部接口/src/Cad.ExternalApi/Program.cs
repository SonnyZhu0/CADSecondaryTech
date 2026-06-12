using Cad.ExternalApi.Options;
using Cad.ExternalApi.Security;
using Cad.ExternalApi.Services;
using Cad.ExternalApi.Services.Adapters;
using Cad.ExternalApi.Services.Notifications;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<IntegrationOptions>(builder.Configuration.GetSection("Integration"));
builder.Services.Configure<CadExecutionOptions>(builder.Configuration.GetSection("CadExecution"));
builder.Services.Configure<PersistenceOptions>(builder.Configuration.GetSection("Persistence"));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<IWorkflowStore, SqlServerWorkflowStore>();
builder.Services.AddSingleton<IWorkflowStoreInitializer, SqlServerWorkflowStoreInitializer>();
builder.Services.AddHttpClient<AutoCadExecutionGateway>();
builder.Services.AddHttpClient<SolidWorksExecutionGateway>();
builder.Services.AddSingleton<ICadExecutionGateway, RoutedCadExecutionGateway>();
builder.Services.AddHttpClient<IIntegrationNotifier, HttpIntegrationNotifier>();
builder.Services.AddScoped<IWorkflowOrchestrator, WorkflowOrchestrator>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var initializer = scope.ServiceProvider.GetRequiredService<IWorkflowStoreInitializer>();
    await initializer.EnsureCreatedAsync(CancellationToken.None);
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<ApiKeyAuthMiddleware>();
app.UseAuthorization();
app.MapControllers();

app.Run();
