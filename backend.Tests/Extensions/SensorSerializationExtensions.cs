using System.Collections.Generic;
using backend.Extensions;
using backend.Sensors;
using Xunit;

namespace backend.Tests.Extensions;

public class SensorSerializationExtensions
{
    [Fact]
    public void ToFlatState_ShouldExtractOnlyLeafValues()
    {
        // Arrange
        var rootDictionary = new Dictionary<string, ISensor>();

        var mcbBatt = new ValueSensor("mcb_batt");
        mcbBatt.UpdateValue(8.4);
        rootDictionary.Add("mcb_batt", mcbBatt);

        var composite = new CompositeSensor("recovery_flags");
        var sep1 = new ValueSensor("SEP_1");
        sep1.UpdateValue(1.0);
        composite.AddChild("SEP_1", sep1);
        rootDictionary.Add("recovery_flags", composite);

        // Act
        var flatState = rootDictionary.ToFlatState();

        // Assert
        Assert.Equal(2, flatState.Count);
        Assert.True(flatState.ContainsKey("mcb_batt"));
        Assert.Equal(8.4, flatState["mcb_batt"]);

        Assert.True(flatState.ContainsKey("SEP_1"));
        Assert.Equal(1.0, flatState["SEP_1"]);

        Assert.False(flatState.ContainsKey("recovery_flags"));
    }
}