using BancadaDigitalAPI.Data;
using BancadaDigitalAPI.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Controllers
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Banco de Dados
builder.Services.AddDbContext<AppDbContext>(opcoes =>
    opcoes.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// Estado Global
builder.Services.AddSingleton<BancadaState>();

// MQTT
builder.Services.AddHostedService<MqttWorker>();

var app = builder.Build();

// Cria banco automaticamente
using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider
         .GetRequiredService<AppDbContext>()
         .Database.EnsureCreated();
}

// Swagger
app.UseSwagger();
app.UseSwaggerUI();

// Arquivos estáticos
app.UseDefaultFiles();
app.UseStaticFiles();

// Controllers
app.MapControllers();

app.Run();