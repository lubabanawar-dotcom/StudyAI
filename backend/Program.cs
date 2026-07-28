using System.Net.Http.Headers;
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

    var requestBody = $$"""
    {
      "contents": [
        {
          "parts": [
            {
              "text": "{{message.Text}}"
            }
          ]
        }
      ]
    }
    """;

    var content = new StringContent(requestBody, Encoding.UTF8, "application/json");

    var response = await client.PostAsync(
        $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent?key={apiKey}",
        content);

    var json = await response.Content.ReadAsStringAsync();

    using var document = JsonDocument.Parse(json);

    var aiReply = document
        .RootElement
        .GetProperty("candidates")[0]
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