using okala_city.Application;
using okala_city.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// 1. Get API Key from configuration
var apiKey = builder.Configuration.GetValue<string>("OpenWeatherMap:ApiKey") 
    ?? throw new InvalidOperationException("OpenWeatherMap:ApiKey not found in configuration.");

// 2. Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 3. Add Application and Infrastructure services (Clean Architecture DI)
builder.Services.AddApplication();
builder.Services.AddInfrastructure(apiKey);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
