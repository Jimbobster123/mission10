using Microsoft.EntityFrameworkCore;
using Mission10Backend.Data;

var builder = WebApplication.CreateBuilder(args);

// Add controller support
builder.Services.AddControllers();

// Allow the React app to call this API
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// Build the full path to the SQLite database file
var dbPath = Path.Combine(builder.Environment.ContentRootPath, "BowlingLeague.sqlite");

// Register the database context
builder.Services.AddDbContext<BowlingLeagueContext>(options =>
    options.UseSqlite($"Data Source={dbPath}"));

// Swagger helps test the API in the browser
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Use Swagger while developing
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Use CORS so React can talk to the API
app.UseCors("AllowReactApp");

app.UseAuthorization();

app.MapControllers();

// Force the app to run on a simple local port
app.Urls.Add("http://localhost:5000");

app.Run();