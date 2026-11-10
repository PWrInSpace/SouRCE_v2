using System.Collections.Generic;
using backend.Extensions;
using backend.Sensors;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace backend.Tests.Extensions;

public class SensorLoggerExtensionsTests
{
    [Fact]
    public void LogSensorDebug_ShouldExecuteWithoutError_WhenServicesAreConfigured()
    {
        var builder = WebApplication.CreateBuilder();
        var sensors = new Dictionary<string, ISensor>
        {
            { "test_sensor", new ValueSensor("test_sensor") }
        };
        builder.Services.AddSingleton<IReadOnlyDictionary<string, ISensor>>(sensors);
        var app = builder.Build();

        var result = Record.Exception(() => app.LogSensorDebug());
        Assert.Null(result);
    }

    [Fact]
    public void LogSensorDebug_ShouldHandleNestedCompositeSensorsCorrectly()
    {
        var builder = WebApplication.CreateBuilder();

        var root = new CompositeSensor("root_composite");
        var childComposite = new CompositeSensor("sub_composite");
        childComposite.AddChild("leaf_value", new ValueSensor("deep_sensor"));

        root.AddChild("sub", childComposite);
        root.AddChild("direct_leaf", new ValueSensor("surface_sensor"));

        var sensors = new Dictionary<string, ISensor>
        {
            { "root", root }
        };

        builder.Services.AddSingleton<IReadOnlyDictionary<string, ISensor>>(sensors);
        var app = builder.Build();

        var exception = Record.Exception(() => app.LogSensorDebug());
        Assert.Null(exception);
    }
}