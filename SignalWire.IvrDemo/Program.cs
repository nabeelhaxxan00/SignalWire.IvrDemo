using SignalWire.IvrDemo.Ivr;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Logging.AddConsole();

var app = builder.Build();

app.MapGet("/healthz", () => Results.Ok(new { status = "ok" }));

app.MapGet("/voice/ivr", (HttpRequest req) =>
{
    var scheme = req.Headers["X-Forwarded-Proto"].FirstOrDefault() ?? req.Scheme;
    var host = req.Headers["X-Forwarded-Host"].FirstOrDefault() ?? req.Host.Value;
    var xml = IvrXml.BuildResponse(null, scheme, host);
    return Results.Content(xml, "application/xml");
});

app.MapPost("/voice/ivr", async (HttpRequest req) =>
{
    string? digits = null;
    
    if (req.ContentType?.Contains("application/x-www-form-urlencoded") == true)
    {
        var form = await req.ReadFormAsync();
        digits = form["Digits"].ToString();
    }
    
    var scheme = req.Headers["X-Forwarded-Proto"].FirstOrDefault() ?? req.Scheme;
    var host = req.Headers["X-Forwarded-Host"].FirstOrDefault() ?? req.Host.Value;
    var xml = IvrXml.BuildResponse(digits, scheme, host);
    return Results.Content(xml, "application/xml");
});

app.Run();