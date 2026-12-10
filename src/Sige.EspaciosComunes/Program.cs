using Sige.EspaciosComunes.Repositories;
using Sige.EspaciosComunes.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Singleton para mantener los datos en memoria entre peticiones
builder.Services.AddSingleton<IEspacioComunRepository, InMemoryEspacioComunRepository>();
builder.Services.AddScoped<IEspacioComunService, EspacioComunService>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();
app.Run();