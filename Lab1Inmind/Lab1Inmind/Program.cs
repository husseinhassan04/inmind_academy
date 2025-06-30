


using Lab1Inmind.Controllers;

var builder = WebApplication.CreateBuilder(args);

// builder.Services.AddSwaggerGen();
//
//
// SwaggerConfiguration.ConfigureService<StudentsController>(services,
//     new SwaggerConstants());

// Register services
builder.Services.AddControllers();

var app = builder.Build();

// Middleware pipeline
app.UseHttpsRedirection();
app.UseAuthorization();


app.MapControllers(); 
app.Run();