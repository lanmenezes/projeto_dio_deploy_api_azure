var builder = WebApplication.CreateBuilder(args);

// Gera o documento OpenAPI (Microsoft.AspNetCore.OpenApi - .NET 8)
builder.Services.AddOpenApi();

var app = builder.Build();

// Publica SEMPRE o JSON do OpenAPI em /openapi/v1.json
app.MapOpenApi();

// Swagger UI (Swashbuckle) apontando para o JSON acima
app.UseSwaggerUI(opts =>
{
    opts.RoutePrefix = "docs";                  // UI em /docs
    opts.SwaggerEndpoint("/openapi/v1.json", "Minha API v1"); // caminho do JSON
});

// ❌ Sem redirecionamento HTTPS (só HTTP)
/// app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing","Bracing","Chilly","Cool","Mild",
    "Warm","Balmy","Hot","Sweltering","Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast = Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast(
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        )
    ).ToArray();

    return forecast;
})
.WithName("GetWeatherForecast");

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
