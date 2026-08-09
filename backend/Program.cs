using System.Text;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

var apiKey = builder.Configuration["GeminiApiKey"];

if (string.IsNullOrWhiteSpace(apiKey))
{
    throw new Exception("Gemini API key not found.");
}

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins("http://127.0.0.1:5500")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddOpenApi();
builder.Services.AddHttpClient();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseCors();

app.MapPost("/ask", async (UserMessage message, IHttpClientFactory httpClientFactory) =>
{
    var client = httpClientFactory.CreateClient();

    var request = new
    {
        system_instruction = new
        {
            parts = new[]
            {
                new
                {
                    text = StudyMatePrompt.SystemPrompt
                }
            }
        },
        contents = new[]
        {
            new
            {
                parts = new[]
                {
                    new
                    {
                        text = $"Student Question:\n\n{message.Text}\n\nRemember: Follow the required response format."
                    }
                }
            }
        }
    };

    var requestBody = JsonSerializer.Serialize(request);

    Console.WriteLine("========== REQUEST ==========");
    Console.WriteLine(requestBody);

    var content = new StringContent(
        requestBody,
        Encoding.UTF8,
        "application/json");

    var response = await client.PostAsync(
        $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent?key={apiKey}",
        content);

    var json = await response.Content.ReadAsStringAsync();

    Console.WriteLine("========== RESPONSE ==========");
    Console.WriteLine(json);

    if (!response.IsSuccessStatusCode)
    {
        return Results.Problem(json);
    }

    using var document = JsonDocument.Parse(json);

    if (!document.RootElement.TryGetProperty("candidates", out var candidates))
    {
        return Results.Problem(
            "Gemini did not return any candidates.\n\n" + json);
    }

    var aiReply = candidates[0]
        .GetProperty("content")
        .GetProperty("parts")[0]
        .GetProperty("text")
        .GetString();

    return Results.Ok(aiReply);
});

app.Run();

public class UserMessage
{
    public string Text { get; set; } = "";
}