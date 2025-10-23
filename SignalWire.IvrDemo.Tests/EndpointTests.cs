using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Text;

namespace SignalWire.IvrDemo.Tests;

public class EndpointTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public EndpointTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task HealthEndpoint_ReturnsOk()
    {
        // Arrange
        var client = _factory.CreateClient();

        // Act
        var response = await client.GetAsync("/healthz");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var content = await response.Content.ReadAsStringAsync();
        Assert.Contains("ok", content);
    }

    [Fact]
    public async Task VoiceIvrEndpoint_WithForwardedHeaders_ReturnsCorrectXml()
    {
        // Arrange
        var client = _factory.CreateClient();
        var formData = new FormUrlEncodedContent(new[]
        {
            new KeyValuePair<string, string>("Digits", "1")
        });

        // Act
        var request = new HttpRequestMessage(HttpMethod.Post, "/voice/ivr")
        {
            Content = formData
        };
        request.Headers.Add("X-Forwarded-Proto", "https");
        request.Headers.Add("X-Forwarded-Host", "test.ngrok.app");

        var response = await client.SendAsync(request);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/xml", response.Content.Headers.ContentType?.MediaType);
        
        var content = await response.Content.ReadAsStringAsync();
        Assert.Contains("action=\"https://test.ngrok.app/voice/ivr\"", content);
        Assert.Contains("Sales menu", content);
    }

    [Fact]
    public async Task VoiceIvrEndpoint_Get_ReturnsWelcomeXml()
    {
        // Arrange
        var client = _factory.CreateClient();

        // Act
        var request = new HttpRequestMessage(HttpMethod.Get, "/voice/ivr");
        request.Headers.Add("X-Forwarded-Proto", "https");
        request.Headers.Add("X-Forwarded-Host", "test.ngrok.app");

        var response = await client.SendAsync(request);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/xml", response.Content.Headers.ContentType?.MediaType);
        
        var content = await response.Content.ReadAsStringAsync();
        Assert.Contains("action=\"https://test.ngrok.app/voice/ivr\"", content);
        Assert.Contains("Welcome to Demo I V R", content);
    }

    [Fact]
    public async Task VoiceIvrEndpoint_WithoutForwardedHeaders_UsesDefaultSchemeAndHost()
    {
        // Arrange
        var client = _factory.CreateClient();
        var formData = new FormUrlEncodedContent(new[]
        {
            new KeyValuePair<string, string>("Digits", "")
        });

        // Act
        var response = await client.PostAsync("/voice/ivr", formData);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var content = await response.Content.ReadAsStringAsync();
        Assert.Contains("Welcome to Demo I V R", content);
    }

    [Fact]
    public async Task VoiceIvrEndpoint_WithDigits2_ReturnsSupportMenu()
    {
        // Arrange
        var client = _factory.CreateClient();
        var formData = new FormUrlEncodedContent(new[]
        {
            new KeyValuePair<string, string>("Digits", "2")
        });

        // Act
        var response = await client.PostAsync("/voice/ivr", formData);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var content = await response.Content.ReadAsStringAsync();
        Assert.Contains("Support menu", content);
    }

    [Fact]
    public async Task VoiceIvrEndpoint_WithDigits3_ReturnsHoursMenu()
    {
        // Arrange
        var client = _factory.CreateClient();
        var formData = new FormUrlEncodedContent(new[]
        {
            new KeyValuePair<string, string>("Digits", "3")
        });

        // Act
        var response = await client.PostAsync("/voice/ivr", formData);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var content = await response.Content.ReadAsStringAsync();
        Assert.Contains("Our hours are 9 A M to 5 P M", content);
    }

    [Fact]
    public async Task VoiceIvrEndpoint_WithDigits9_ReturnsMainMenu()
    {
        // Arrange
        var client = _factory.CreateClient();
        var formData = new FormUrlEncodedContent(new[]
        {
            new KeyValuePair<string, string>("Digits", "9")
        });

        // Act
        var response = await client.PostAsync("/voice/ivr", formData);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var content = await response.Content.ReadAsStringAsync();
        Assert.Contains("Welcome back", content);
        Assert.Contains("Press 1 for Sales, 2 for Support, 3 for Hours", content);
    }
}
