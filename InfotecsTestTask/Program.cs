using InfotecsTestTask.Database;
using InfotecsTestTask.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddTransient<ICsvParser, CsvParser>();
builder.Services.AddTransient<IResultsCalculator, ResultsCalculator>();
builder.Services.AddTransient<DatabaseContext>();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo 
    { 
        Title = "Timescale data parser API", 
        Version = "v1",
        Description = "Test task for Infotecs"
    });
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI(o =>
{
    o.SwaggerEndpoint("/swagger/v1/swagger.json", "Timescale data parser API");
});

app.MapControllers();

app.Run();