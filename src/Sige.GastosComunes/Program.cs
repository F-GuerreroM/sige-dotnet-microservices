using Sige.GastosComunes.Repositories;
using Sige.GastosComunes.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<IGastoComunRepository, InMemoryGastoComunRepository>();
builder.Services.AddScoped<IGastoComunService, GastoComunService>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();
app.Run();