using System.Text.Json;
using backend.Configuration;
using Xunit;

namespace backend.Tests.Configuration;

public class SensorDtoTests
{
    [Fact]
    public void SensorDto_ShouldCaptureExtensionDataCorrectly()
    {
        // Arrange
        string json = @"{
            ""sensorsKeys"": [ ""a"", ""b"" ],
            ""custom_dynamic_field"": 42
        }";

        // Act
        var dto = JsonSerializer.Deserialize<SensorDto>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        // Assert
        Assert.NotNull(dto);
        Assert.NotNull(dto.DynamicChildren);
        Assert.True(dto.DynamicChildren.ContainsKey("custom_dynamic_field"));
    }
}
