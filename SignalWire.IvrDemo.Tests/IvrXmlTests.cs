using SignalWire.IvrDemo.Ivr;
using Xunit;

namespace SignalWire.IvrDemo.Tests;

public class IvrXmlTests
{
    [Fact]
    public void BuildResponse_WithNullDigits_ReturnsWelcomeMessage()
    {
        // Arrange
        var scheme = "https";
        var host = "abc.ngrok-free.app";

        // Act
        var result = IvrXml.BuildResponse(null, scheme, host);

        // Assert
        Assert.Contains("<Gather", result);
        Assert.Contains("action=\"https://abc.ngrok-free.app/voice/ivr\"", result);
        Assert.Contains("Welcome to Demo I V R", result);
    }

    [Fact]
    public void BuildResponse_WithDigits1_ReturnsSalesMenu()
    {
        // Arrange
        var scheme = "https";
        var host = "abc.ngrok-free.app";

        // Act
        var result = IvrXml.BuildResponse("1", scheme, host);

        // Assert
        Assert.Contains("Sales menu", result);
        Assert.Contains("action=\"https://abc.ngrok-free.app/voice/ivr\"", result);
    }

    [Fact]
    public void BuildResponse_WithDigits2_ReturnsSupportMenu()
    {
        // Arrange
        var scheme = "https";
        var host = "abc.ngrok-free.app";

        // Act
        var result = IvrXml.BuildResponse("2", scheme, host);

        // Assert
        Assert.Contains("Support menu", result);
    }

    [Fact]
    public void BuildResponse_WithDigits3_ReturnsHoursMenu()
    {
        // Arrange
        var scheme = "https";
        var host = "abc.ngrok-free.app";

        // Act
        var result = IvrXml.BuildResponse("3", scheme, host);

        // Assert
        Assert.Contains("Our hours are 9 A M to 5 P M", result);
    }

    [Fact]
    public void BuildResponse_WithDigits9_ReturnsMainMenu()
    {
        // Arrange
        var scheme = "https";
        var host = "abc.ngrok-free.app";

        // Act
        var result = IvrXml.BuildResponse("9", scheme, host);

        // Assert
        Assert.Contains("Welcome back", result);
        Assert.Contains("Press 1 for Sales, 2 for Support, 3 for Hours", result);
    }

    [Fact]
    public void BuildResponse_WithEmptyDigits_ReturnsWelcomeMessage()
    {
        // Arrange
        var scheme = "https";
        var host = "abc.ngrok-free.app";

        // Act
        var result = IvrXml.BuildResponse("", scheme, host);

        // Assert
        Assert.Contains("Welcome to Demo I V R", result);
    }

    [Fact]
    public void BuildResponse_WithInvalidDigits_ReturnsWelcomeMessage()
    {
        // Arrange
        var scheme = "https";
        var host = "abc.ngrok-free.app";

        // Act
        var result = IvrXml.BuildResponse("5", scheme, host);

        // Assert
        Assert.Contains("Welcome to Demo I V R", result);
    }
}
