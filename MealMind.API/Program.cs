var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
// Always enable Swagger for development/testing
app.UseSwagger();
app.UseSwaggerUI();

// Comment out HTTPS redirection temporarily to avoid issues
// app.UseHttpsRedirection();

// Add a simple root endpoint
app.MapGet("/", () => new {
    message = "MealMind API is running!",
    swagger = "/swagger",
    endpoints = new[] { "/api/recipes", "/api/mealplans" }
});

app.MapControllers();

app.Run();
