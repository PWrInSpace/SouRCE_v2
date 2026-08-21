using backend.Extensions;
using backend.Sensors;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Configuration.AddJsonFile("SensorConfig.json", optional: false, reloadOnChange: true);

builder.Services.AddSensorsInfrastructure(builder.Configuration);

var app = builder.Build();

// LOG SENSORÓW
app.LogSensorDebug();
// -------------------------------------

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.Run();
