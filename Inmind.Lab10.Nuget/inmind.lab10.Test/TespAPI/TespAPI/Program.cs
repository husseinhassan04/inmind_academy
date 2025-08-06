using inmind.lab10.Implementation;
using inmind.lab10.TextFormatterService;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//publishes the implementation as version 1.0.1 but it didn't show in rider, so i had to republish it under the name inmind.lab10.implementation2
builder.Services.AddScoped<ITextFormatter,TextFormatter>();
builder.Services.AddScoped<ITextStatistics,TextStatistics>();
builder.Services.AddScoped<ITextInput,TextInput>();





var app = builder.Build();
using var scope = app.Services.CreateScope();
var services = scope.ServiceProvider;
var formatter = services.GetRequiredService<ITextFormatter>();
var statistics = services.GetRequiredService<ITextStatistics>();
var input = services.GetRequiredService<ITextInput>();

// Use the services
Console.WriteLine(formatter.ToCamelCase(" hi hi hi"));
Console.WriteLine(formatter.ToPascalCase(" hi hi hi"));
Console.WriteLine(formatter.ToSnakeCase(" hi hi hi"));
Console.WriteLine(formatter.ToKebabCase(" hi hi hi"));

Console.WriteLine(statistics.CountWordsAsync("hi hi hi"));
Console.WriteLine(statistics.CountCharactersAsync("hi hi hi"));
Console.WriteLine(statistics.LeastCommonWordAsync("hi hi hi bye"));
Console.WriteLine(statistics.MostCommonWordAsync("hi hi bye"));

Console.WriteLine(await input.LoadFromUrlAsync("https://www.merriam-webster.com/dictionary/anything"));
Console.WriteLine(await input.LoadFromFileAsync("C:\\Users\\Lenovo\\Desktop\\CCE\\InMind.ai\\Session3\\Session3\\dbfirst.txt"));

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
    {
        var forecast = Enumerable.Range(1, 5).Select(index =>
                new WeatherForecast
                (
                    DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                    Random.Shared.Next(-20, 55),
                    summaries[Random.Shared.Next(summaries.Length)]
                ))
            .ToArray();
        return forecast;
    })
    .WithName("GetWeatherForecast")
    .WithOpenApi();

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}