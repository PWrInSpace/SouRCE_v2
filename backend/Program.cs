using backend.Sensors;
using backend.Sensors.Services;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddSensorsInfrastructure(builder.Configuration);

WebApplication app = builder.Build();

_ = app.Services.GetRequiredService<ISensorRegistry>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.Run();
