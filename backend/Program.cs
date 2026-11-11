using backend.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Configuration.AddJsonFile("config/CommandConfig.json", optional: false, reloadOnChange: true);
builder.Services.AddCommandsInfrastructure(builder.Configuration);

var app = builder.Build();

app.LogCommandsDebug();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGet("/api/commands", (backend.Commands.ICommandManager commandManager) =>
{
    return Results.Ok(commandManager.CommandsList);
});

app.Run();

