

using Lab1Inmind.Filters;
using Lab1Inmind.Middlewares;
using Lab1Inmind.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddControllers();

builder.Services.AddScoped<IStudentService, StudentService>();
builder.Services.AddScoped<IDateService, DateService>();

builder.Services.AddControllers(options =>
{
    options.Filters.Add<CallerHeaderFilter>();
});


var app = builder.Build();

app.UseStaticFiles();



// Middleware pipeline
app.UseHttpsRedirection();
app.UseAuthorization();

app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "My API v1");
    options.RoutePrefix = string.Empty;
    
});


app.MapControllers(); 
app.UseMiddleware<RequestLoggingMiddleware>();

app.Run();