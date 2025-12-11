using TablaPeriodicaLadoClienteU3.Models.Entities;
using TablaPeriodicaLadoClienteU3.Repositories;
using TablaPeriodicaLadoClienteU3.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddScoped<TablaService>();
builder.Services.AddDbContext<TablaPeriodicaContext>();
builder.Services.AddScoped(typeof(Repository<>));
var app = builder.Build();

app.UseFileServer();
app.MapControllers();

app.Run();
