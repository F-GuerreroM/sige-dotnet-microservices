using Sige.Pagos.Repositories;
using Sige.Pagos.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<IPagoRepository, InMemoryPagoRepository>();
builder.Services.AddScoped<IPagoService, PagoService>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();
app.Run();