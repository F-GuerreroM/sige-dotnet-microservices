using Sige.Reservas.Repositories;
using Sige.Reservas.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<IReservaRepository, InMemoryReservaRepository>();
builder.Services.AddSingleton<IMorosidadService, InMemoryMorosidadService>();
builder.Services.AddScoped<IReservaService, ReservaService>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();
app.Run();