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
        // Arrange
        var composite = new CompositeSensor("gpsSensor");
        var child = new ValueSensor("latitude");

        // Act
        composite.AddChild("latitude", child);
        var children = composite.GetChildren();

        // Assert
        Assert.Single(children);
        Assert.True(children.ContainsKey("latitude"));
        Assert.Equal(child, children["latitude"]);
        Assert.Equal(child, composite.GetChild("latitude"));
    }

    [Fact]
    public void GetValue_ShouldReturnNaN_ForCompositeSensor()
    {
        // Arrange
        var composite = new CompositeSensor("recovery_flags");

        // Act & Assert
        Assert.True(double.IsNaN(composite.GetValue()));
    }

    [Fact]
    public void GetChild_ShouldThrowKeyNotFoundException_WhenKeyDoesNotExist()
    {
        // Arrange
        var composite = new CompositeSensor("root");

        // Act & Assert
        Assert.Throws<KeyNotFoundException>(() => composite.GetChild("non_existent"));
    }

    [Fact]
    public void AddChild_ShouldThrowArgumentException_WhenKeyIsNullOrEmpty()
    {
        // Arrange
        var composite = new CompositeSensor("root");
        var sensor = new ValueSensor("temp");

        // Act & Assert
        Assert.Throws<ArgumentException>(() => composite.AddChild("", sensor));
        Assert.Throws<ArgumentException>(() => composite.AddChild("   ", sensor));
    }
}
