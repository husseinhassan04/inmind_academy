using inmind.lab10.Implementation;
using inmind.lab10.TextFormatterService;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


builder.Services.AddScoped<ITextFormatter,ITextFormatter>();

ITextFormatter textFormatter = new TextFormatter();

Console.WriteLine(textFormatter.ToCamelCase(" hi hi hi"));
Console.WriteLine(textFormatter.ToPascalCase(" hi hi hi"));
Console.WriteLine(textFormatter.ToSnakeCase(" hi hi hi"));
Console.WriteLine(textFormatter.ToKebabCase(" hi hi hi"));

ITextStatistics textStatistics = new TextStatistics();

Console.WriteLine(textStatistics.CountWordsAsync("hi hi hi"));
Console.WriteLine(textStatistics.CountCharactersAsync("hi hi hi"));
Console.WriteLine(textStatistics.LeastCommonWordAsync("hi hi hi bye"));
Console.WriteLine(textStatistics.MostCommonWordAsync("hi hi bye"));

ITextInput textInput = new TextInput();
// Console.WriteLine(textInput.LoadFromUrlAsync("https://www.merriam-webster.com/dictionary/anything"));
// Console.WriteLine(textInput.LoadFromFileAsync("C:\\Users\\Lenovo\\Desktop\\CCE\\InMind.ai\\Session3\\Session3\\dbfirst.txt"));




var app = builder.Build();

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