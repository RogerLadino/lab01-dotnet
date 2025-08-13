using CompanyEmployees.Extensions;
using CompanyEmployees.Services;
using Serilog;

var builder = WebApplication.CreateBuilder(args);


// Add services to the container.

builder.Services.ConfigureCors();
builder.Services.ConfigureIISIntegration();

// Inyectar la interfaz

builder.Services.AddKeyedScoped<IPlayerGenerator, BetterPlayerGenerator>("player");
builder.Services.AddKeyedScoped<IPlayerGenerator, PlayerGenerator>("betterPlayer");

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.ConfigureLoggerService();

builder.Host.UseSerilog((hostContext, configuration) =>
{
    configuration.ReadFrom.Configuration(hostContext.Configuration);
});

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
