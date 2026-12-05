using System;
using System.Collections.Generic;
using backend.Sensors;
using Xunit;

namespace backend.Tests.Sensors;

public class CompositeSensorTests
{
    [Fact]
    public void AddChild_ShouldStoreChildCorrectly()
    {
        var composite = new CompositeSensor("gpsSensor");
        var child = new ValueSensor("latitude");

        composite.AddChild("latitude", child);
        var children = composite.GetChildren();

        Assert.Single(children);
        Assert.True(children.ContainsKey("latitude"));
        Assert.Equal(child, children["latitude"]);
        Assert.Equal(child, composite.GetChild("latitude"));
    }

    [Fact]
    public void Value_ShouldReturnNaN_ForCompositeSensor()
    {
        var composite = new CompositeSensor("recovery_flags");
        Assert.True(double.IsNaN(composite.Value));
    }

    [Fact]
    public void GetChild_ShouldThrowKeyNotFoundException_WhenKeyDoesNotExist()
    {
        var composite = new CompositeSensor("root");
        Assert.Throws<KeyNotFoundException>(() => composite.GetChild("non_existent"));
    }

    [Fact]
    public void AddChild_ShouldThrowArgumentException_WhenKeyIsNullOrEmpty()
    {
        var composite = new CompositeSensor("root");
        var sensor = new ValueSensor("temp");

        Assert.Throws<ArgumentException>(() => composite.AddChild("", sensor));
        Assert.Throws<ArgumentException>(() => composite.AddChild("   ", sensor));
    }
}